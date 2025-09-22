// Decompiled with JetBrains decompiler
// Type: RYL_Model_Converter.Model_Viewer.Camera
// Assembly: RYL Model Converter, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 271746DD-D98F-4686-9746-5B8318E282C1
// Assembly location: C:\Users\alper\Desktop\rModel\RYL Model Converter.exe

using Microsoft.Xna.Framework;
using System;

#nullable disable
namespace RYL_Model_Converter.Model_Viewer
{
  public sealed class Camera
  {
    private static float _elapsed;
    private static Camera _camera;
    private Matrix _proj;
    private Matrix _view;
    private Vector3 _lastMousePosition = new Vector3(0.0f, 0.0f, 0.0f);
    private Vector3 _currentMousePosition = new Vector3(0.0f, 0.0f, 0.0f);
    private Vector3 _right = new Vector3(1f, 0.0f, 0.0f);
    private Vector3 _up = new Vector3(0.0f, 1f, 0.0f);
    public Vector3 _look;
    private Vector3 _position;

    public static float ElapsedTime
    {
      get => Camera._elapsed;
      set => Camera._elapsed = value;
    }

    public static Camera DefaultCamera
    {
      get => Camera._camera;
      set => Camera._camera = value;
    }

    public Matrix View => this._view;

    public Matrix Projection => this._proj;

    public Vector3 Right
    {
      get => this._right;
      set => this._right = value;
    }

    public Vector3 Position
    {
      get => this._position;
      set => this._position = value;
    }

    public Vector3 UpVector
    {
      get => this._up;
      set => this._up = value;
    }

    public Vector3 LookAt
    {
      get => this._look;
      set => this._look = value;
    }

    public float AspectRatio { get; private set; }

    public float Fov => 0.7853982f;

    public float NearClip => 10f;

    public float FarClip => 1000000f;

    public static Matrix RotationAxis(Vector3 vec, float angle)
    {
      float num1 = (float) Math.Cos((double) angle);
      float num2 = (float) Math.Sin((double) angle);
      float num3 = 1f - num1;
      return Matrix.Transpose(new Matrix(num3 * vec.X * vec.X + num1, (float) ((double) num3 * (double) vec.X * (double) vec.Y + (double) num2 * (double) vec.Z), (float) ((double) num3 * (double) vec.X * (double) vec.Z + (double) num2 * (double) vec.Y), 0.0f, (float) ((double) num3 * (double) vec.X * (double) vec.Y - (double) num2 * (double) vec.Z), num3 * vec.Y * vec.Y + num1, (float) ((double) num3 * (double) vec.Y * (double) vec.Z + (double) num2 * (double) vec.X), 0.0f, (float) ((double) num3 * (double) vec.X * (double) vec.Z + (double) num2 * (double) vec.Y), (float) ((double) num3 * (double) vec.Y * (double) vec.Z - (double) num2 * (double) vec.X), num3 * vec.Z * vec.Z + num1, 0.0f, 0.0f, 0.0f, 0.0f, 1f));
    }

    public static void Normalize(Plane p)
    {
      float num = p.Normal.Length();
      p.Normal.X *= num;
      p.Normal.Y *= num;
      p.Normal.Z *= num;
      p.D *= num;
    }

    public Camera(Vector3 eye, Vector3 target)
    {
      this.AspectRatio = 1.33333337f;
      this._proj = Matrix.CreatePerspectiveFieldOfView(this.Fov, this.AspectRatio, this.NearClip, this.FarClip);
      this._position = eye;
      this._look = target;
      this._up = Vector3.Up;
      this._right = Vector3.Right;
      this.Orbit(0.0f, 50f);
    }

    public void WindowChanged(int width, int height)
    {
      this.AspectRatio = (float) width / (float) height;
      this._proj = Matrix.CreatePerspectiveFieldOfView(this.Fov, this.AspectRatio, this.NearClip, this.FarClip);
    }

    public void Strafe(float units) => this._position += this._right * units * Camera.ElapsedTime;

    public void Fly(float units) => this._position += this._up * units * Camera.ElapsedTime;

    public void Land(float units) => this._position -= this._up * units * Camera.ElapsedTime;

    public void Walk(float units) => this._position += this._look * units * Camera.ElapsedTime;

    public void Pitch(float angle)
    {
      Matrix matrix1 = new Matrix();
      Matrix matrix2 = Camera.RotationAxis(this._right, angle * Camera.ElapsedTime);
      this._up = Vector3.Transform(this._up, matrix2);
      this._look = Vector3.Transform(this._look, matrix2);
    }

    public void Yaw(float angle)
    {
      Matrix matrix1 = new Matrix();
      Matrix matrix2 = Camera.RotationAxis(this._up, angle * Camera.ElapsedTime);
      this._right = Vector3.Transform(this._right, matrix2);
      this._look = Vector3.Transform(this._look, matrix2);
    }

    public void Roll(float angle)
    {
      Matrix matrix1 = new Matrix();
      Matrix matrix2 = Camera.RotationAxis(this._look, angle * Camera.ElapsedTime);
      this._right = Vector3.Transform(this._right, matrix2);
      this._up = Vector3.Transform(this._up, matrix2);
    }

    public void RotateByMouse(Vector3 pos)
    {
      float radians = (float) (-(double) pos.X * 0.004999999888241291);
      Matrix matrix = Camera.RotationAxis(this._right, (float) (-(double) pos.Y * 0.004999999888241291));
      this._look = Vector3.Transform(this._look, matrix);
      this._up = Vector3.Transform(this._up, matrix);
      Matrix rotationY = Matrix.CreateRotationY(radians);
      this._look = Vector3.Transform(this._look, rotationY);
      this._right = Vector3.Transform(this._right, rotationY);
    }

    public void Orbit(float yaw, float pitch)
    {
      float radians = (float) (-(double) yaw * 0.004999999888241291);
      Matrix matrix = Camera.RotationAxis(this._right, (float) (-(double) pitch * 0.004999999888241291));
      this._look = Vector3.Transform(this._look, matrix);
      this._position = Vector3.Transform(this._position, matrix);
      this._up = Vector3.Transform(this._up, matrix);
      Matrix rotationY = Matrix.CreateRotationY(radians);
      this._look = Vector3.Transform(this._look, rotationY);
      this._position = Vector3.Transform(this._position, rotationY);
      this._right = Vector3.Transform(this._right, rotationY);
    }

    public void Update()
    {
      Matrix matrix = new Matrix();
      this._look.Normalize();
      this._up = -Vector3.Cross(this._look, this._right);
      this._up.Normalize();
      this._right = -Vector3.Cross(this._up, this._look);
      float num1 = -Vector3.Dot(this._right, this._position);
      float num2 = -Vector3.Dot(this._up, this._position);
      float num3 = -Vector3.Dot(this._look, this._position);
      matrix.M11 = this._right.X;
      matrix.M12 = this._up.X;
      matrix.M13 = this._look.X;
      matrix.M14 = 0.0f;
      matrix.M21 = this._right.Y;
      matrix.M22 = this._up.Y;
      matrix.M23 = this._look.Y;
      matrix.M24 = 0.0f;
      matrix.M31 = this._right.Z;
      matrix.M32 = this._up.Z;
      matrix.M33 = this._look.Z;
      matrix.M34 = 0.0f;
      matrix.M41 = num1;
      matrix.M42 = num2;
      matrix.M43 = num3;
      matrix.M44 = 1f;
      this._view = matrix;
    }
  }
}
