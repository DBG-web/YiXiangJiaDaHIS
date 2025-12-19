using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace YiXiangJiaDaHIS.Model.Analysis
{
    public class PrescriptionsItem
    {

        /// <summary>
        /// 科室代码
        /// </summary>
        public string deptCode { get; set; }
        /// <summary>
        /// 科室名称
        /// </summary>
        public string deptName { get; set; }
        /// <summary>
        /// 医生代码
        /// </summary>
        public string doctorCode { get; set; }
        /// <summary>
        /// 医生名称
        /// </summary>
        public string doctorName { get; set; }
        /// <summary>
        /// 职称编码
        /// </summary>
        public string positionCode { get; set; }
        /// <summary>
        /// 职称名称
        /// </summary>
        public string positionName { get; set; }
        /// <summary>
        /// 药房代码
        /// </summary>
        public string pharmacyCode { get; set; }
        /// <summary>
        /// 药房名称
        /// </summary>
        public string pharmacyName { get; set; }
        /// <summary>
        /// 处方单号
        /// </summary>
        public string id { get; set; }
        /// <summary>
        /// 处方理由
        /// </summary>
        public string reason { get; set; }
        /// <summary>
        /// 是否加急,ON-加急、OFF-不加急，默认OFF
        /// </summary>
        public string urgent { get; set; }
        /// <summary>
        /// 处方开具时间
        /// </summary>
        public string genTime { get; set; }
        /// <summary>
        /// 是否新处方，true/false，默认为true
        /// </summary>
        public string isNew { get; set; }
        /// <summary>
        /// 门诊/住院标识，OP-门诊、IP-住院
        /// </summary>
        public string opIp { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<MedicinesItem> medicines { get; set; }

        /// <summary>
        /// 医嘱类型
        /// </summary>
        public string adviceType { get; set; }

    }
}
