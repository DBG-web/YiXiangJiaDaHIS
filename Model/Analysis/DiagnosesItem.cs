using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace YiXiangJiaDaHIS.Model.Analysis
{
    public class DiagnosesItem
    {

        /// <summary>
        /// 根据诊断类型，为ICD10编码或病生理名称（肝功能不全、肾功能不全）
        /// </summary>
        public string code { get; set; }
        /// <summary>
        /// 诊断名称
        /// </summary>
        public string name { get; set; }
        /// <summary>
        /// 诊断类型，ICD10，STATUS-病/生理
        /// </summary>
        public string type { get; set; }

    }
}
