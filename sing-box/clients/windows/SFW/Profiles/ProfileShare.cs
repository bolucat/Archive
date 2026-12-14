using System.Buffers.Binary;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text.Json;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using QRCoder;
using Windows.System;
using Windows.UI;

namespace SFW.Profiles;

internal static class ProfileShare
{
    private static readonly Uri QrsInfoUri = new("https://github.com/qifi-dev/qrs");

    public static async Task ShowLinkAsync(XamlRoot root, string link, string title = "QR code")
    {
        var image = new Image { Width = 300, Height = 300, Stretch = Stretch.Uniform };
        var frame = WrapQrImage(image);
        Render(image, await Task.Run(() => Generate(link)));
        var dialog = new ContentDialog
        {
            XamlRoot = root,
            Title = title,
            Content = frame,
            CloseButtonText = "Close",
        };
        DialogQueue.TrackRootSize(dialog, size =>
        {
            var side = Math.Clamp(Math.Min(size.Width - 120, size.Height - 200), 180, 320);
            image.Width = side;
            image.Height = side;
        });
        await DialogQueue.ShowAsync(dialog);
    }

    public static async Task ShowFileAsync(XamlRoot root, string fileName, byte[] data)
    {
        var encoder = await Task.Run(() => new QrsEncoder(fileName, data));
        var image = new Image { Width = 280, Height = 280, Stretch = Stretch.Uniform };
        var frame = WrapQrImage(image);

        var speedValue = new TextBlock { Text = "10", Style = (Style)Application.Current.Resources["DetailStyle"], VerticalAlignment = VerticalAlignment.Center };
        var speed = new Slider { Minimum = 1, Maximum = 60, StepFrequency = 1, Value = 10 };
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(speed, "FPS");

        var sizeValue = new TextBlock { Text = "500", Style = (Style)Application.Current.Resources["DetailStyle"], VerticalAlignment = VerticalAlignment.Center };
        var size = new Slider { Minimum = 100, Maximum = 1500, StepFrequency = 100, Value = 500 };
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(size, "Slice size");

        var sliceChanged = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        speed.ValueChanged += (_, _) => speedValue.Text = ((int)speed.Value).ToString();
        size.ValueChanged += (_, _) =>
        {
            sizeValue.Text = ((int)size.Value).ToString();
            Interlocked.Exchange(ref sliceChanged, new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously)).TrySetResult();
        };

        var controls = new StackPanel
        {
            Spacing = 12,
            Children =
            {
                frame,
                BuildSliderField("FPS", speedValue, speed),
                BuildSliderField("Slice size", sizeValue, size),
            },
        };
        var scroll = new ScrollViewer
        {
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            Content = controls,
        };

        var dialog = new ContentDialog
        {
            XamlRoot = root,
            Title = "QRS code",
            Content = scroll,
            SecondaryButtonText = "What is QRS",
            CloseButtonText = "Close",
        };
        dialog.SecondaryButtonClick += async (_, args) =>
        {
            args.Cancel = true;
            try { await Launcher.LaunchUriAsync(QrsInfoUri); }
            catch (Exception error) { System.Diagnostics.Trace.TraceWarning(error.Message); }
        };
        DialogQueue.TrackRootSize(dialog, rootSize =>
        {
            var side = Math.Clamp(Math.Min(rootSize.Width - 120, rootSize.Height - 310), 180, 300);
            image.Width = side;
            image.Height = side;
            scroll.MaxHeight = Math.Clamp(rootSize.Height - 180, 200, 560);
        });

        var shown = DialogQueue.ShowAsync(dialog);
        try
        {
            int previous = 0;
            while (!shown.IsCompleted)
            {
                var slice = (int)size.Value;
                var waiter = Volatile.Read(ref sliceChanged).Task;
                var elapsed = Environment.TickCount64;
                if (previous != slice || encoder.Count > 1)
                {
                    var pixels = await Task.Run(() => Generate(encoder.Next(slice)));
                    if (shown.IsCompleted) break;
                    Render(image, pixels);
                    previous = slice;
                }
                if (encoder.Count <= 1 && previous == slice)
                {
                    await Task.WhenAny(shown, waiter);
                    continue;
                }
                var remaining = 1000 / Math.Max(1, (int)speed.Value) - (Environment.TickCount64 - elapsed);
                await Task.WhenAny(shown, waiter, Task.Delay((int)Math.Max(1, remaining)));
            }
            await shown;
        }
        finally
        {
            if (!shown.IsCompleted) DialogQueue.Close(dialog);
        }
    }

    private static Border WrapQrImage(Image image) => new()
    {
        HorizontalAlignment = HorizontalAlignment.Center,
        CornerRadius = new CornerRadius(8),
        Background = new SolidColorBrush(Color.FromArgb(255, 255, 255, 255)),
        Child = image,
    };

    private static StackPanel BuildSliderField(string label, TextBlock valueText, Slider slider)
    {
        var header = new Grid();
        header.ColumnDefinitions.Add(new ColumnDefinition());
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        header.Children.Add(new TextBlock { Text = label, VerticalAlignment = VerticalAlignment.Center });
        Grid.SetColumn(valueText, 1);
        header.Children.Add(valueText);
        return new StackPanel { Spacing = 2, Children = { header, slider } };
    }

    private static (int Side, int[] Pixels) Generate(string input)
    {
        using var generator = new QRCodeGenerator();
        using var code = generator.CreateQrCode(input, QRCodeGenerator.ECCLevel.L);
        var matrix = code.ModuleMatrix;
        int scale = Math.Max(4, (int)Math.Ceiling(640.0 / matrix.Count));
        int side = matrix.Count * scale;
        var pixels = new int[side * side];
        for (int row = 0; row < matrix.Count; row++)
        {
            var line = pixels.AsSpan(row * scale * side, side);
            for (int col = 0; col < matrix.Count; col++)
                line.Slice(col * scale, scale).Fill(matrix[row][col] ? unchecked((int)0xff000000) : -1);
            for (int i = 1; i < scale; i++)
                line.CopyTo(pixels.AsSpan((row * scale + i) * side, side));
        }
        return (side, pixels);
    }

    private static void Render(Image image, (int Side, int[] Pixels) frame)
    {
        if (image.Source is not WriteableBitmap bitmap || bitmap.PixelWidth != frame.Side)
            image.Source = bitmap = new WriteableBitmap(frame.Side, frame.Side);
        using var stream = bitmap.PixelBuffer.AsStream();
        stream.Write(MemoryMarshal.AsBytes(frame.Pixels.AsSpan()));
        bitmap.Invalidate();
    }

    private sealed class QrsEncoder
    {
        private readonly byte[] _payload;
        private readonly uint _checksum;
        private int _size;
        private int _frame;
        public int Count { get; private set; }

        public QrsEncoder(string fileName, byte[] data)
        {
            using var header = new MemoryStream();
            using (var writer = new Utf8JsonWriter(header))
            {
                writer.WriteStartObject();
                writer.WriteString("filename", fileName);
                writer.WriteString("contentType", "application/octet-stream");
                writer.WriteEndObject();
            }
            var length = (int)header.Length;
            var raw = new byte[8 + length + data.Length];
            BinaryPrimitives.WriteInt32BigEndian(raw, length);
            header.GetBuffer().AsSpan(0, length).CopyTo(raw.AsSpan(4));
            BinaryPrimitives.WriteInt32BigEndian(raw.AsSpan(length + 4), data.Length);
            data.CopyTo(raw, length + 8);
            uint crc = uint.MaxValue;
            foreach (byte value in raw)
            {
                crc ^= value;
                for (int i = 0; i < 8; i++)
                    crc = (crc >> 1) ^ ((crc & 1) != 0 ? 0xedb88320u : 0);
            }
            _checksum = ~crc;
            using var compressed = new MemoryStream();
            using (var zlib = new ZLibStream(compressed, CompressionLevel.Fastest)) zlib.Write(raw);
            _payload = compressed.ToArray();
        }

        public string Next(int size)
        {
            if (_size != size)
            {
                Count = (_payload.Length + size - 1) / size;
                _size = size;
                _frame = 0;
            }
            var indices = new HashSet<int>();
            if (_frame < Count)
            {
                indices.Add(_frame);
            }
            else
            {
                var random = Random.Shared;
                var degree = Math.Min(Math.Min(Count, 32), 1 + (int)(1 / (1 - random.NextDouble() + 1.0 / Count)));
                while (indices.Count < degree) indices.Add(random.Next(Count));
            }
            _frame = (_frame + 1) % (Count + (Count + 2) / 3);
            using var stream = new MemoryStream();
            using var writer = new BinaryWriter(stream);
            writer.Write(indices.Count);
            foreach (var index in indices) writer.Write(index);
            writer.Write(Count);
            writer.Write(_payload.Length);
            writer.Write(_checksum ^ (uint)Count);
            var body = new byte[size];
            foreach (var index in indices)
            {
                int offset = index * size;
                int length = Math.Min(size, _payload.Length - offset);
                for (int i = 0; i < length; i++) body[i] ^= _payload[offset + i];
            }
            writer.Write(body);
            return "https://qrss.netlify.app/#" + Convert.ToBase64String(stream.GetBuffer(), 0, (int)stream.Length);
        }
    }
}
