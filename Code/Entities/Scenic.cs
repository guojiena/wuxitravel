namespace qimo.Code.Entities
{
    /// <summary>
    /// 景区实体类（唯一定义）
    /// </summary>
    public class Scenic
    {
        public string Name { get; set; }
        public double Lng { get; set; } // 经度
        public double Lat { get; set; } // 纬度
    }
}