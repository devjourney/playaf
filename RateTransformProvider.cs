using NAudio.Wave;

namespace PlayAf;

public class RateTransformProvider : ISampleProvider
{
    private readonly ISampleProvider _source;
    private readonly float _rate;
    private readonly int _quality;
    private readonly int _channels;
    private float[] _sourceBuffer = Array.Empty<float>();
    private int _sourceBufferValid;
    private int _sourceBufferOffset;
    private double _position;

    public WaveFormat WaveFormat => _source.WaveFormat;

    public RateTransformProvider(ISampleProvider source, float rate, int quality)
    {
        _source = source;
        _rate = rate;
        _quality = quality;
        _channels = source.WaveFormat.Channels;
    }

    public int Read(float[] buffer, int offset, int count)
    {
        int framesRequested = count / _channels;
        int framesWritten = 0;

        while (framesWritten < framesRequested)
        {
            int sourceFramesNeeded = (int)(framesRequested * _rate) + 4;
            int sourceSamplesNeeded = sourceFramesNeeded * _channels;

            EnsureSourceBuffer(sourceSamplesNeeded);

            int intPos = (int)_position;
            double frac = _position - intPos;

            if (intPos + 1 >= _sourceBufferValid / _channels)
            {
                RefillSourceBuffer(sourceSamplesNeeded);
                intPos = (int)_position;
                frac = _position - intPos;

                if (intPos + 1 >= _sourceBufferValid / _channels)
                    break;
            }

            for (int ch = 0; ch < _channels; ch++)
            {
                int idx0 = intPos * _channels + ch;
                int idx1 = (intPos + 1) * _channels + ch;

                float sample;
                if (_quality == 1 && intPos >= 1 && intPos + 2 < _sourceBufferValid / _channels)
                {
                    float s0 = _sourceBuffer[_sourceBufferOffset + (intPos - 1) * _channels + ch];
                    float s1 = _sourceBuffer[_sourceBufferOffset + idx0];
                    float s2 = _sourceBuffer[_sourceBufferOffset + idx1];
                    float s3 = _sourceBuffer[_sourceBufferOffset + (intPos + 2) * _channels + ch];
                    sample = CubicInterpolate(s0, s1, s2, s3, (float)frac);
                }
                else
                {
                    float s1 = _sourceBuffer[_sourceBufferOffset + idx0];
                    float s2 = _sourceBuffer[_sourceBufferOffset + idx1];
                    sample = s1 + (s2 - s1) * (float)frac;
                }

                buffer[offset + framesWritten * _channels + ch] = sample;
            }

            framesWritten++;
            _position += _rate;
        }

        return framesWritten * _channels;
    }

    private void EnsureSourceBuffer(int samplesNeeded)
    {
        if (_sourceBuffer.Length < samplesNeeded + _sourceBufferOffset)
        {
            var newBuffer = new float[samplesNeeded * 2];
            if (_sourceBufferValid > 0)
            {
                Array.Copy(_sourceBuffer, _sourceBufferOffset, newBuffer, 0, _sourceBufferValid);
                _sourceBufferOffset = 0;
            }
            _sourceBuffer = newBuffer;
        }
    }

    private void RefillSourceBuffer(int samplesNeeded)
    {
        int consumed = (int)_position * _channels;
        if (consumed > 0 && consumed < _sourceBufferValid)
        {
            int remaining = _sourceBufferValid - consumed;
            Array.Copy(_sourceBuffer, _sourceBufferOffset + consumed, _sourceBuffer, 0, remaining);
            _sourceBufferValid = remaining;
            _sourceBufferOffset = 0;
            _position -= (int)_position;
        }
        else if (consumed >= _sourceBufferValid)
        {
            _sourceBufferValid = 0;
            _sourceBufferOffset = 0;
            _position = 0;
        }

        int toRead = samplesNeeded - _sourceBufferValid;
        if (toRead > 0)
        {
            EnsureSourceBuffer(_sourceBufferValid + toRead);
            int read = _source.Read(_sourceBuffer, _sourceBufferOffset + _sourceBufferValid, toRead);
            _sourceBufferValid += read;
        }
    }

    private static float CubicInterpolate(float y0, float y1, float y2, float y3, float t)
    {
        float a0 = y3 - y2 - y0 + y1;
        float a1 = y0 - y1 - a0;
        float a2 = y2 - y0;
        float a3 = y1;
        return a0 * t * t * t + a1 * t * t + a2 * t + a3;
    }
}
