using System;
using System.Runtime.InteropServices;

namespace ImageLearning.UI.Native
{
    internal static class EngineBridge
    {
        private const string DllName = "ImageLearning.Engine.dll";

        // ===================================================
        // CREATE
        // ===================================================
        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
        public static extern IntPtr CreateAlgorithm(
            int type, //Tên thuật toán
            string path, // path ảnh
            int p0, // color=0/gray=1
            int p1, // param
            int p2, // option 1
            int p3  // option 2
        );
        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
        public static extern IntPtr RunAlgorithmFull(
            int type, //Tên thuật toán
            string path, // path ảnh
            int p0, // color=0/gray=1
            int p1, // param
            int p2, // option 1
            int p3,  // option 2
            out int width,
            out int height,
            out int channels,
            out int stride);
        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern IntPtr GetSampleMatrix(
                int startX,
                int startY,
                int roiWidth,
                int roiHeight,
                out int width,
                out int height,
                out int channels,
                out int stride);
        // ===================================================
        // STEP CONTROL
        // ===================================================
        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern void StepForward(IntPtr handle);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern void StepBackward(IntPtr handle);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern void Reset(IntPtr handle);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        public static extern bool IsFinished(IntPtr handle);


        // ===================================================
        // IMAGE
        // ===================================================
        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern IntPtr GetImage(
            IntPtr handle,
            out int width,
            out int height,
            out int channels,
            out int stride
        );


        // ===================================================
        // LOG
        // ===================================================
        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern IntPtr GetLog(IntPtr handle);


        // ===================================================
        // DESTROY
        // ===================================================
        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern void Destroy(IntPtr handle);
    }
}