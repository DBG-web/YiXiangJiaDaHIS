using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace YiXiangJiaDaHIS.Model.Analysis
{
    public class MedicinesItem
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
        /// 给药途径代码
        /// </summary>
        public string administration { get; set; }
        /// <summary>
        /// 用药天数
        /// </summary>
        public string days { get; set; }
        /// <summary>
        /// 用药量
        /// </summary>
        public string dose { get; set; }
        /// <summary>
        /// 用量单位
        /// </summary>
        public string doseUnit { get; set; }
        /// <summary>
        /// 频次代码
        /// </summary>
        public string freq { get; set; }
        /// <summary>
        /// 药品医保代码，可为空
        /// </summary>
        public string insuranceNo { get; set; }
        /// <summary>
        /// 开药量（包装规格数量）
        /// </summary>
        public string quantity { get; set; }
        /// <summary>
        /// 包装规格
        /// </summary>
        public string spec { get; set; }
        /// <summary>
        /// 组号
        /// </summary>
        public string @group { get; set; }
        /// <summary>
        /// （住院）用药开始时间（YYYY-MM-DD HH:mm:SS
        /// </summary>
        public string beginTime { get; set; }
        /// <summary>
        /// （住院）用药结束时间（YYYY-MM-DD HH:mm:SS
        /// </summary>
        public string endTime { get; set; }
        /// <summary>
        /// （手术）是否预防用药
        /// </summary>
        public string preventiveFlag { get; set; }
        /// <summary>
        /// （住院）住院单号
        /// </summary>
        public string otno { get; set; }
        /// <summary>
        /// （手术）签名医师工号
        /// </summary>
        public string signerCode { get; set; }
        /// <summary>
        /// （住院）授权时间
        /// </summary>
        public string accreditDate { get; set; }
        /// <summary>
        /// （住院）允许用药时间
        /// </summary>
        public string accreditHour { get; set; }
        /// <summary>
        /// （住院）允许用药次数
        /// </summary>
        public string accreditTimes { get; set; }

        /// <summary>
        /// 特殊煎服方式
        /// </summary>
        public string takingMethod { get; set; }

        /// <summary>
        /// 用药理由
        /// </summary>
        public string reason { get; set; }

    }
}
