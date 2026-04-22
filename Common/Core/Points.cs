namespace Common.Core
{
    /// <summary>
    /// 浮点类型的xy坐标
    /// </summary>
    public class PointD
    {
        public double X { get; set; }

        public double Y { get; set; }

        public PointD()
        {

        }

        public PointD(double x,double y)
        {
            X = x;
            Y = y;
        }

        public override string ToString()
        {
            return $"x:{X:f3},y:{Y:f3}";
        }
    }

    /// <summary>
    /// 浮点类型的3点坐标xyz
    /// </summary>
    public class Point3D
    {
        public double X { get; set; }

        public double Y { get; set; }

        public double Z { get; set; }

        public Point3D()
        {

        }

        public Point3D(double x, double y,double z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public override string ToString()
        {
            return $"x:{X:f3},y:{Y:f3},z:{Z:f3}";
        }
    }
}
