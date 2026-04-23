using System.Collections.Generic;
using qimo.Code.Entities;

namespace qimo.Code.Data
{
    /// <summary>
    /// 地铁线路数据存储（仅引用，不重复定义SubwayLine）
    /// </summary>
    public static class SubwayLineData
    {
        public static List<SubwayLine> GetAllSubwayLines()
        {
            return new List<SubwayLine>
        {
            new SubwayLine
            {
                Name = "地铁1号线",
                Color = "#e67e22",
                Points = new List<SubwayPoint>
                {
                    new SubwayPoint { Lat = 31.530, Lng = 120.285 }, // 清名桥站
                    new SubwayPoint { Lat = 31.535, Lng = 120.288 }, // 太湖广场站
                    new SubwayPoint { Lat = 31.540, Lng = 120.293 }, // 南禅寺站
                    new SubwayPoint { Lat = 31.545, Lng = 120.296 }, // 三阳广场站
                    new SubwayPoint { Lat = 31.550, Lng = 120.299 }  // 胜利门站
                }
            },
            new SubwayLine
            {
                Name = "地铁2号线",
                Color = "#27ae60",
                Points = new List<SubwayPoint>
                {
                    new SubwayPoint { Lat = 31.560, Lng = 120.300 }, // 东林广场站
                    new SubwayPoint { Lat = 31.555, Lng = 120.298 }, // 三阳广场站（换乘站）
                    new SubwayPoint { Lat = 31.550, Lng = 120.295 }, // 五爱广场站
                    new SubwayPoint { Lat = 31.545, Lng = 120.290 }  // 梁溪大桥站
                }
            }
        };
        }
    }
}