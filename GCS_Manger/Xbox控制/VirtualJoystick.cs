using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

public class VirtualJoystick : Control
{
    private Point _center;
    private Point _currentPosition;
    private int _radius;
    private int _thumbRadius;
    private bool _isDragging;

    private Color _backgroundCircleColor;
    private Color _thumbColor;

    public event EventHandler<Point> OnJoystickMove;

    public VirtualJoystick()
    {
        this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
        this.BackColor = Color.Transparent;

        _radius = 100;
        _thumbRadius = 30;
        _backgroundCircleColor = Color.LightGray;
        _thumbColor = Color.Red;
        _center = new Point(_radius, _radius);
        _currentPosition = _center;
        this.Size = new Size(_radius * 2, _radius * 2);
    }
    /// <summary>
    /// 轮廓半径
    /// </summary>
    public int Radius
    {
        get => _radius;
        set
        {
            _radius = value;
            _center = new Point(_radius, _radius);
            _currentPosition = _center;
            this.Size = new Size(_radius * 2, _radius * 2);
            Invalidate();
        }
    }
    /// <summary>
    /// 遥感圆半径
    /// </summary>
    public int ThumbRadius
    {
        get => _thumbRadius;
        set
        {
            _thumbRadius = value;
            Invalidate();
        }
    }
    /// <summary>
    /// 轮廓圆颜色
    /// </summary>
    public Color BackgroundCircleColor
    {
        get => _backgroundCircleColor;
        set
        {
            _backgroundCircleColor = value;
            Invalidate();
        }
    }
    /// <summary>
    /// 摇杆颜色
    /// </summary>
    public Color ThumbColor
    {
        get => _thumbColor;
        set
        {
            _thumbColor = value;
            Invalidate();
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        g.FillEllipse(new SolidBrush(_backgroundCircleColor), 0, 0, _radius * 2, _radius * 2);
        g.FillEllipse(new SolidBrush(_thumbColor), _currentPosition.X - _thumbRadius, _currentPosition.Y - _thumbRadius, _thumbRadius * 2, _thumbRadius * 2);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (IsInsideThumb(e.Location))
        {
            _isDragging = true;
        }
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (_isDragging)
        {
            var offset = new Point(e.X - _center.X, e.Y - _center.Y);
            var distance = Math.Sqrt(offset.X * offset.X + offset.Y * offset.Y);

            if (distance > _radius - _thumbRadius)
            {
                var angle = Math.Atan2(offset.Y, offset.X);
                offset.X = (int)((_radius - _thumbRadius) * Math.Cos(angle));
                offset.Y = (int)((_radius - _thumbRadius) * Math.Sin(angle));
            }

            _currentPosition = new Point(_center.X + offset.X, _center.Y + offset.Y);
            Invalidate();

            OnJoystickMove?.Invoke(this, offset);
        }
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        _isDragging = false;
        _currentPosition = _center;
        Invalidate();
    }

    private bool IsInsideThumb(Point point)
    {
        return Math.Sqrt((point.X - _currentPosition.X) * (point.X - _currentPosition.X) + (point.Y - _currentPosition.Y) * (point.Y - _currentPosition.Y)) <= _thumbRadius;
    }
}

