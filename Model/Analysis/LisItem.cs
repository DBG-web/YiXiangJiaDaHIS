using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace YiXiangJiaDaHIS.Model.Analysis
{
    public class LisItem
    {

        /// <summary>
        /// 检验、检查标记 examine-检验, inspect-检查
        /// </summary>
        public string lisFlag { get; set; }
        /// <summary>
        /// 微生物送检标识 false-否, true-是
        /// </summary>
        public string macFlag { get; set; }
        /// <summary>
        /// 检验、检查单号
        /// </summary>
        public string no { get; set; }
        /// <summary>
        /// 检验、检查项目名称
        /// </summary>
        public string projectName { get; set; }
        /// <summary>
        /// 检验、检查结果出具日期,可为空
        /// </summary>
        public string resultDate { get; set; }
        /// <summary>
        /// 检验样本编码
        /// </summary>
        public string sampleCode { get; set; }
        /// <summary>
        /// 检验样本名称
        /// </summary>
        public string sampleName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<ItemsItem> items { get; set; }

    }
}
