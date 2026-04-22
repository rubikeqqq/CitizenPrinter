using Common.Core;
using System;
using System.Collections.Generic;

namespace Common.Algorithm
{
    /// <summary>
    ///     旋转矩阵计算
    /// </summary>
    public class AMath
    {
        /// <summary>
        ///     一个点绕圆心转一定角度后求转动后的坐标
        /// </summary>
        /// <param name="rotationX">需要转动的点的坐标x</param>
        /// <param name="rotationY">需要转动的点坐标y</param>
        /// <param name="rotationAngle">转动的角度(非弧度)</param>
        /// <param name="cirX">圆心坐标x</param>
        /// <param name="cirY">圆心坐标y</param>
        /// <param name="rotatedX">转动后的坐标x</param>
        /// <param name="rotatedY">转动后的坐标y</param>
        /// <returns></returns>
        public static bool Math_Transfer(
            double rotationX,
            double rotationY,
            double rotationAngle,
            double cirX,
            double cirY,
            out double rotatedX,
            out double rotatedY
        )
        {
            /*
                (rx0, ry0)为旋转中心， ( x, y)为被旋转的点， (x0,y0)旋转后的点
                x0= cos (a) * (x-rx0) – sin (a) * (y-ry0) +rx0
                y0= cos (a) * (y-ry0) + sin (a) * (x-rx0) +ry0
            */

            rotatedX =
                Math.Cos(rotationAngle) * (rotationX - cirX)
                - Math.Sin(rotationAngle) * (rotationY - cirY)
                + cirX;
            rotatedY =
                Math.Cos(rotationAngle) * (rotationY - cirY)
                + Math.Sin(rotationAngle) * (rotationX - cirX)
                + cirY;
            rotatedX = Math.Round(rotatedX, 3);
            rotatedY = Math.Round(rotatedY, 3);
            return true;
        }


        /// <summary>
        /// 多个点拟合圆并给出圆心坐标
        /// </summary>
        /// <param name="pts">多点坐标</param>
        /// <param name="epsilon"></param>
        /// <returns></returns>
        public static PointD FitCenter(List<PointD> pts, double epsilon = 0.1)
        {
            double totalX = 0, totalY = 0;
            int setCount = 0;

            for (int i = 0; i < pts.Count; i++)
            {
                for (int j = 1; j < pts.Count; j++)
                {
                    for (int k = 2; k < pts.Count; k++)
                    {
                        double delta = (pts[k].X - pts[j].X) * (pts[j].Y - pts[i].Y) - (pts[j].X - pts[i].X) * (pts[k].Y - pts[j].Y);

                        if (Math.Abs(delta) > epsilon)
                        {
                            double ii = Math.Pow(pts[i].X, 2) + Math.Pow(pts[i].Y, 2);
                            double jj = Math.Pow(pts[j].X, 2) + Math.Pow(pts[j].Y, 2);
                            double kk = Math.Pow(pts[k].X, 2) + Math.Pow(pts[k].Y, 2);

                            double cx = ((pts[k].Y - pts[j].Y) * ii + (pts[i].Y - pts[k].Y) * jj + (pts[j].Y - pts[i].Y) * kk) / (2 * delta);
                            double cy = -((pts[k].X - pts[j].X) * ii + (pts[i].X - pts[k].X) * jj + (pts[j].X - pts[i].X) * kk) / (2 * delta);

                            totalX += cx;
                            totalY += cy;

                            setCount++;
                        }
                    }
                }
            }

            if (setCount == 0)
            {
                //failed
                return default;
            }

            return new PointD((float)totalX / setCount, (float)totalY / setCount);
        }

        /// <summary>
        /// 根据2个点和之间的夹角计算圆心（向量法）
        /// </summary>
        /// <param name="x1">第一个点的x坐标</param>
        /// <param name="y1">第一个点的y坐标</param>
        /// <param name="x2">第二个点的x坐标</param>
        /// <param name="y2">第二个点的y坐标</param>
        /// <param name="angle">2个点之间的夹角</param>
        /// <returns>返回圆心坐标x,y和半径r</returns>
        public static (double centerX, double centerY, double rad) CalculateCircleCenter1(double x1, double y1, double x2, double y2, double angle)
        {
            // 计算两点的中点
            double midX = (x1 + x2) / 2;
            double midY = (y1 + y2) / 2;

            // 计算向量AB
            double deltaX = x2 - x1;
            double deltaY = y2 - y1;
            double distance = Math.Sqrt(deltaX * deltaX + deltaY * deltaY);

            // 计算中点到圆心的距离
            double radius = (distance / 2) / Math.Tan(angle / 2 * (Math.PI / 180)); // 将角度转换为弧度

            // 计算单位向量
            double unitX = deltaX / distance;
            double unitY = deltaY / distance;

            // 计算垂直于AB的方向（顺时针和逆时针两个方向）
            double orthogonalX = -unitY;
            double orthogonalY = unitX;

            // 计算两个可能的圆心
            double center1X = midX + orthogonalX * radius;
            double center1Y = midY + orthogonalY * radius;

            double center2X = midX - orthogonalX * radius;
            double center2Y = midY - orthogonalY * radius;

            // 计算半径
            double rad = Math.Sqrt(Math.Pow(x1 - center1X, 2) + Math.Pow(y1 - center1Y, 2));

            // 返回两个可能的圆心（可以根据需要选择其中一个）
            return (center1X, center1Y, rad);
        }

        /// <summary>
        /// 根据2个点和之间的夹角计算圆心（三角函数法）
        /// </summary>
        /// <param name="x1">第一个点的x坐标</param>
        /// <param name="y1">第一个点的y坐标</param>
        /// <param name="x2">第二个点的x坐标</param>
        /// <param name="y2">第二个点的y坐标</param>
        /// <param name="angle">2个点之间的夹角</param>
        /// <returns>返回圆心坐标x,y和半径r</returns>
        /// <returns></returns>
        public static (double centerX, double centerY, double rad) CalculateCircleCenter2(double x1, double y1, double x2,
            double y2, double angle)
        {
            double x = ((x1 + x2) * (1 - Math.Cos(angle / 180 * Math.PI)) + (y1 - y2) * Math.Sin(angle / 180 * Math.PI)) /
                       (2 - 2 * Math.Cos(angle / 180 * Math.PI));
            double y = ((x2 - x1) * Math.Sin(angle / 180 * Math.PI) + (y1 + y2) * (1 - Math.Cos(angle / 180 * Math.PI))) /
                       (2 - 2 * Math.Cos(angle / 180 * Math.PI));

            //半径
            double rad = Math.Sqrt(Math.Pow(x1 - x, 2) + Math.Pow(y1 - y, 2));
            return (x, y, rad);
        }

    }
}