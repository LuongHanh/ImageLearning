#pragma once

#ifdef IMAGEENGINE_EXPORTS
#define ENGINE_API __declspec(dllexport)
#else
#define ENGINE_API __declspec(dllimport)
#endif

extern "C"
{
    // ===== BASIC =====
    ENGINE_API void Grayscale(unsigned char* src, int w, int h, int c, unsigned char* dst);
    ENGINE_API void Brightness(unsigned char* src, int w, int h, int c, int beta, unsigned char* dst);
    ENGINE_API void Contrast(unsigned char* src, int w, int h, int c, double alpha, unsigned char* dst);
    ENGINE_API void Gamma(unsigned char* src, int w, int h, int c, double gamma, unsigned char* dst);
    ENGINE_API void Threshold(unsigned char* src, int w, int h, int thresh, unsigned char* dst);

    // ===== ADVANCED =====
    ENGINE_API void Denoise(unsigned char* src, int w, int h, int c, unsigned char* dst);
    ENGINE_API void Smooth(unsigned char* src, int w, int h, int c, unsigned char* dst);
    ENGINE_API void Edge(unsigned char* src, int w, int h, int method, unsigned char* dst);
    ENGINE_API void HistogramEqual(unsigned char* src, int w, int h, unsigned char* dst);
    ENGINE_API void Morph(unsigned char* src, int w, int h, int type, int ksize, unsigned char* dst);
}
