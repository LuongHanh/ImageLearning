using ImageLearning.UI.Native;
using System;
using System.Runtime.InteropServices;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace ImageLearning.UI.Services
{
    public class EngineService : IDisposable
    {
        private IntPtr _handle = IntPtr.Zero;

        public bool IsCreated => _handle != IntPtr.Zero;

        // ===================================================
        // CREATE
        // ===================================================
        public void Create(
            int type,
            string imagePath,
            int p0 = 0,
            int p1 = 0,
            int p2 = 0,
            int p3 = 0)
        {
            Destroy(); // nếu có engine cũ thì huỷ trước

            _handle = EngineBridge.CreateAlgorithm(
                type,
                imagePath,
                p0,
                p1,
                p2,
                p3
            );

            if (_handle == IntPtr.Zero)
                throw new Exception("Failed to create engine.");
        }

        // ===================================================
        // STEP CONTROL
        // ===================================================
        public void StepForward()
        {
            if (!IsCreated) return;
            EngineBridge.StepForward(_handle);
        }

        public void StepBackward()
        {
            if (!IsCreated) return;
            EngineBridge.StepBackward(_handle);
        }

        public void Reset()
        {
            if (!IsCreated) return;
            EngineBridge.Reset(_handle);
        }

        public bool IsFinished()
        {
            if (!IsCreated) return true;
            return EngineBridge.IsFinished(_handle);
        }

        // ===================================================
        // IMAGE
        // ===================================================
        public BitmapSource GetImage()
        {
            if (!IsCreated) return null;

            IntPtr dataPtr = EngineBridge.GetImage(
                _handle,
                out int width,
                out int height,
                out int channels,
                out int stride
            );

            if (dataPtr == IntPtr.Zero)
                return null;

            int bytesPerPixel = channels;

            int bufferSize = stride * height;
            byte[] buffer = new byte[bufferSize];

            Marshal.Copy(dataPtr, buffer, 0, bufferSize);

            PixelFormat format =
                channels == 1 ? PixelFormats.Gray8 :
                channels == 3 ? PixelFormats.Bgr24 :
                channels == 4 ? PixelFormats.Bgra32 :
                throw new Exception("Unsupported channel count");

            var bitmap = BitmapSource.Create(
                width,
                height,
                96,
                96,
                format,
                null,
                buffer,
                stride
            );

            bitmap.Freeze();
            return bitmap;
        }
        public BitmapSource GetSampleImage(
            int startX,
            int startY,
            int roiWidth,
            int roiHeight)
        {
            IntPtr ptr = EngineBridge.GetSampleMatrix(
                startX,
                startY,
                roiWidth,
                roiHeight,
                out int width,
                out int height,
                out int channels,
                out int stride);

            if (ptr == IntPtr.Zero)
                return null;

            int bufferSize = stride * height;
            byte[] managedBuffer = new byte[bufferSize];

            Marshal.Copy(ptr, managedBuffer, 0, bufferSize);

            PixelFormat format =
                channels == 1 ? PixelFormats.Gray8 :
                channels == 3 ? PixelFormats.Bgr24 :
                channels == 4 ? PixelFormats.Bgra32 :
                throw new Exception("Unsupported channel count");

            var bitmap = BitmapSource.Create(
                width,
                height,
                96,
                96,
                format,
                null,
                managedBuffer,
                stride);

            bitmap.Freeze();
            return bitmap;
        }
        // ===================================================
        // LOG
        // ===================================================
        public string GetLog()
        {
            if (!IsCreated) return string.Empty;

            IntPtr ptr = EngineBridge.GetLog(_handle);
            if (ptr == IntPtr.Zero)
                return string.Empty;

            return Marshal.PtrToStringAnsi(ptr);
        }

        // ===================================================
        // DESTROY
        // ===================================================
        public void Destroy()
        {
            if (_handle != IntPtr.Zero)
            {
                EngineBridge.Destroy(_handle);
                _handle = IntPtr.Zero;
            }
        }

        public void Dispose()
        {
            Destroy();
            GC.SuppressFinalize(this);
        }

        ~EngineService()
        {
            Destroy();
        }
        public BitmapSource RunFullBitmap(
            int type,
            string path,
            int p0,
            int p1,
            int p2,
            int p3)
        {
            IntPtr ptr = EngineBridge.RunAlgorithmFull(
                type,
                path,
                p0,
                p1,
                p2,
                p3,
                out int width,
                out int height,
                out int channels,
                out int stride);
            // DEBUG
            Console.WriteLine("===== ENGINE DATA =====");
            Console.WriteLine($"width={width}");
            Console.WriteLine($"height={height}");
            Console.WriteLine($"channels={channels}");
            Console.WriteLine($"stride={stride}");
            if (ptr == IntPtr.Zero)
                return null;

            PixelFormat format =
                channels == 1 ? PixelFormats.Gray8 :
                channels == 3 ? PixelFormats.Bgr24 :
                channels == 4 ? PixelFormats.Bgra32 :
                throw new Exception("Unsupported channel count");

            int bufferSize = stride * height;

            byte[] buffer = new byte[bufferSize];

            Marshal.Copy(ptr, buffer, 0, bufferSize);
            Console.WriteLine($"bufferSize={bufferSize}");
            Console.WriteLine($"first bytes={buffer[0]} {buffer[1]} {buffer[2]} {buffer[3]}");
            Console.WriteLine($"EXPECTED STRIDE={width * channels}");
            var bitmap = BitmapSource.Create(
                width,
                height,
                96,
                96,
                format,
                null,
                buffer,
                stride
            );

            bitmap.Freeze();
            Console.WriteLine("Bitmap created");
            return bitmap;
        }
    }
}