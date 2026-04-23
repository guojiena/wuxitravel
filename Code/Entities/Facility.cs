namespace qimo.Code.Entities
{
    /// <summary>
    /// 设施实体类（唯一定义）
    /// </summary>
    public class Facility
    {
        public string Name { get; set; }
        public double Lat { get; set; }
        public double Lng { get; set; }
        public string Icon { get; set; } // FontAwesome图标类
        public string Color { get; set; } // 图标颜色
        public string Address { get; set; } // 地址
        public string Type { get; set; } // 餐饮类型/分类（可选）
        public string Level { get; set; } // 酒店等级（可选）
    }
}