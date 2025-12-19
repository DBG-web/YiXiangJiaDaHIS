using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace YiXiangJiaDaHIS.Model.Analysis
{
    public class ItemsItem
    {

        /// <summary>
        /// 检验、检查编号
        /// </summary>
        public string code { get; set; }
        /// <summary>
        /// 结果参考范围下限
        /// </summary>
        public string lower { get; set; }
        /// <summary>
        /// 检验、检查名称
        /// </summary>
        public string name { get; set; }
        /// <summary>
        /// 结果值的单位
        /// </summary>
        public string uom { get; set; }
        /// <summary>
        /// 结果参考范围上限
        /// </summary>
        public string upper { get; set; }
        /// <summary>
        /// 检验、检查结果，可为空
        /// </summary>
        public string value { get; set; }

    }
}
