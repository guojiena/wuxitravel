using System.Collections.Generic;
namespace qimo.Code.Entities
{
    /// <summary>
    /// 地铁坐标点类（替代值元组，避免低版本C#报错）
    /// </summary>
    public class SubwayPoint
    {
        public double Lat { get; set; }
        public double Lng { get; set; }
    }

    /// <summary>
    /// 地铁线路实体类（唯一定义）
    /// </summary>
    public class SubwayLine
    {
        public string Name { get; set; }
        public string Color { get; set; }
        public List<SubwayPoint> Points { get; set; } // 替换值元组，避免冲突
    }
}