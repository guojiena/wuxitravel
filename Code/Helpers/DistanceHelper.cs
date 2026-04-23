using System;
using System.Collections.Generic;
using qimo.Code.Entities;

namespace qimo.Code.Helpers
{
    /// <summary>
    /// 距离计算工具类（适配重构后的SubwayLine/SubwayPoint）
    /// </summary>
    public static class DistanceHelper
    {
        private const double EarthRadiusKm = 6371; // 地球半径（公里）

        /// <summary>
        /// 计算两点间距离（公里）
        /// </summary>
        public static double CalculateDistance(double lat1, double lng1, double lat2, double lng2)
        {
            var dLat = ToRadians(lat2 - lat1);
            var dLng = ToRadians(lng2 - lng1);

            lat1 = ToRadians(lat1);
            lat2 = ToRadians(lat2);

            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                    Math.Sin(dLng / 2) * Math.Sin(dLng / 2) * Math.Cos(lat1) * Math.Cos(lat2);
            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return EarthRadiusKm * c;
        }

        /// <summary>
        /// 判断地铁线路是否在指定半径内（适配SubwayPoint）
        /// </summary>
        public static bool IsLineInRadius(SubwayLine line, double centerLat, double centerLng, double radius)
        {
            foreach (var point in line.Points)
            {
                if (CalculateDistance(centerLat, centerLng, point.Lat, point.Lng) <= radius)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 角度转弧度
        /// </summary>
        private static double ToRadians(double angle)
        {
            return angle * Math.PI / 180;
        }
    }
}