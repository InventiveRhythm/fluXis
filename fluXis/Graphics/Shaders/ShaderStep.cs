using System;
using System.Collections.Generic;
using System.Linq;
using fluXis.Map.Structures.Events.Shaders;
using JetBrains.Annotations;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Colour;
using osu.Framework.Graphics.Primitives;
using osu.Framework.Graphics.Rendering;
using osu.Framework.Graphics.Shaders;
using osu.Framework.Timing;
using osuTK;

namespace fluXis.Graphics.Shaders;

public abstract class ShaderStep : IHasStrengths
{
    protected virtual string VertexShader => VertexShaderDescriptor.TEXTURE_2;
    protected abstract string FragmentShader { get; }

    protected IShader Shader { get; private set; }

    public abstract ShaderType Type { get; }
    public ShaderTransformHandler TransformHandler { get; }

    public bool UsingVeldrid = true;

    [NotNull]
    public List<float> Strengths
    {
        get
        {
            if (field is not null) return field;

            // We have to guarantee that it is not null AND has the minimum parameters that we can index into
            // otherwise it will always throw.
            field = [.. Enumerable.Repeat(0, Type.GetMinParams())];

            return field;
        }

        set;
    }

    public virtual bool ShouldRender => Strengths.Any(s => s > 0);
    public virtual int Passes => 1;

    protected SRGBColour DrawColor { get; set; } = Colour4.White;

    public FrameTimeInfo Time { get; set; }
    public IFrameBuffer TargetBuffer { get; set; }
    public int CurrentPass { get; set; }

    protected ShaderStep()
    {
        TransformHandler = new ShaderTransformHandler(this);
    }

    public virtual void LoadShader(ShaderManager shaders)
    {
        Shader = shaders.Load(VertexShader, FragmentShader);
    }

    protected virtual void EnsureBuffer(IRenderer renderer, ref IFrameBuffer buffer, Vector2 size)
    {
        buffer ??= renderer.CreateFrameBuffer();
        buffer.Size = size;
    }

    public virtual void EnsureParameters(IRenderer renderer) { }
    public abstract void UpdateParameters(IFrameBuffer current);

    public virtual void DrawBuffer(IRenderer renderer, IFrameBuffer current, IFrameBuffer target)
    {
    }

    protected virtual void DrawScaledBuffer(IRenderer renderer, IFrameBuffer src, IFrameBuffer dst, IShader shader, bool forceProjection = true)
    {
        if (forceProjection)
        {
            renderer.PushOrtho(new RectangleF(0, 0, dst.Size.X, dst.Size.Y));
        }

        dst.Bind();
        shader?.Bind();

        var drawRect = new RectangleF(0, 0, dst.Size.X, dst.Size.Y);
        renderer.DrawFrameBuffer(src, drawRect, Colour4.White);

        shader?.Unbind();
        dst.Unbind();

        if (forceProjection)
        {
            renderer.PopOrtho();
        }
    }
}

public abstract class ShaderStep<T> : ShaderStep
    where T : unmanaged, IEquatable<T>
{
    protected IUniformBuffer<T> ParameterBuffer { get; set; }

    public override void EnsureParameters(IRenderer renderer) => ParameterBuffer ??= renderer.CreateUniformBuffer<T>();

    public override void DrawBuffer(IRenderer renderer, IFrameBuffer current, IFrameBuffer target)
    {
        var name = typeof(T).Name;
        Shader.BindUniformBlock($"m_{name}", ParameterBuffer);
        Shader.Bind();
        DrawFrameBuffer(renderer, current);
        Shader.Unbind();
    }

    protected void DrawFrameBuffer(IRenderer renderer, IFrameBuffer buffer)
        => renderer.DrawFrameBuffer(buffer, new RectangleF(0, 0, buffer.Texture.Width, buffer.Texture.Height), ColourInfo.SingleColour(DrawColor));
}
