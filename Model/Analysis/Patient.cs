using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace YiXiangJiaDaHIS.Model.Analysis
{
    public class Patient
    {

        /// <summary>
        /// 出生日期，格式（YYYY-MM-DD）
        /// </summary>
        public string birth { get; set; }
        /// <summary>
        /// 就诊卡号
        /// </summary>
        public string treatCode { get; set; }
        /// <summary>
        /// 婴幼儿标识，0-非婴幼儿，1-婴幼儿
        /// </summary>
        public string isInfant { get; set; }
        /// <summary>
        /// 孕周，单位（周）
        /// </summary>
        public string gestationWeek { get; set; }
        /// <summary>
        /// 身高，单位cm
        /// </summary>
        public string height { get; set; }
        /// <summary>
        /// 医保卡号
        /// </summary>
        public string insuranceNo { get; set; }
        /// <summary>
        /// 患者姓名
        /// </summary>
        public string name { get; set; }
        /// <summary>
        /// 性别，MALE-男、FEMALE-女
        /// </summary>
        public string sex { get; set; }
        /// <summary>
        /// 体重，单位kg
        /// </summary>
        public string weight { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<AllergicsItem> allergics { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<DiagnosesItem> diagnoses { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<LisItem> lis { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<OtsItem> ots { get; set; }

    }
}
