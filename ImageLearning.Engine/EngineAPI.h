#pragma once

#ifdef IMAGEENGINE_EXPORTS
#define ENGINE_API __declspec(dllexport)
#else
#define ENGINE_API __declspec(dllimport)
#endif

extern "C"
{
    // ===================================================
    // CREATE
    // ===================================================
    // p1, p2 = tham số thuật toán (UI truyền vào)
    // ===================================================
    ENGINE_API void* __cdecl CreateAlgorithm(
        int type, //Tên thuật toán
        const wchar_t* path, //path ảnh
        int p0, // color=0/gray=1
        int p1, // param
        int p2, // option 1
        int p3  // option 2
        //...có thể mở rộng đến option n
    );


    // ===================================================
    // STEP CONTROL
    // ===================================================
    ENGINE_API void __cdecl StepForward(void* handle);
    ENGINE_API void __cdecl StepBackward(void* handle);
    ENGINE_API void __cdecl Reset(void* handle);
    ENGINE_API bool __cdecl IsFinished(void* handle);


    // ===================================================
    // IMAGE
    // ===================================================
    ENGINE_API unsigned char* __cdecl GetImage(
        void* handle,
        int* width,
        int* height,
        int* channels,
        int* stride
    );


    // ===================================================
    // LOG
    // ===================================================
    ENGINE_API const char* __cdecl GetLog(void* handle);


    // ===================================================
    // DESTROY
    // ===================================================
    ENGINE_API void __cdecl Destroy(void* handle);


    // ===================================================
    // FULL RUN (NO STEP)
    // ===================================================
        ENGINE_API unsigned char* __cdecl RunAlgorithmFull(
            int type, //Tên thuật toán
            const wchar_t* path, //path ảnh
            int p0, // color=0/gray=1
            int p1, // param
            int p2, // option 1
            int p3,  // option 2
            //...có thể mở rộng đến option n
            int* width,
            int* height,
            int* channels,
            int* stride
        );

        ENGINE_API unsigned char* GetSampleMatrix(
            int startX,
            int startY,
            int roiWidth,
            int roiHeight,
            int* width,
            int* height,
            int* channels,
            int* stride);
}
