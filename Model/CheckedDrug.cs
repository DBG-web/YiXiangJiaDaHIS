using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YiXiangJiaDaHIS.Model
{
    public class CheckedDrug
    {
        /// <summary>
        /// 医院药品编码
        /// </summary>
        public string code { get; set; }
        /// <summary>
        /// 药品名称
        /// </summary>
        public string name { get; set; }
        /// <summary>
        /// 包装规格
        /// </summary>
        public string spec { get; set; }
        /// <summary>
        /// 单次量
        /// </summary>
        public string dose { get; set; }
        /// <summary>
        /// 单次量单位
        /// </summary>
        public string doseUnit { get; set; }
        /// <summary>
        /// 包装规格
        /// </summary>
        public string quantity { get; set; }
        /// <summary>
        /// 药品医保代码，可为空
        /// </summary>
        public string insuranceNo { get; set; }
    }
}
