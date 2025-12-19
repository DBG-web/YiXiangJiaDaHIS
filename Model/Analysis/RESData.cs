using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace YiXiangJiaDaHIS.Model.Analysis
{
    public class RESData
    {

        /// <summary>
        /// 分析结果标识，0-没问题，1-有问题
        /// </summary>
        public string code { get; set; }
        /// <summary>
        /// 分析单号
        /// </summary>
        public string detectionNo { get; set; }

    }
}
