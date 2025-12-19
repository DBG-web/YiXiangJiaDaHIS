using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace YiXiangJiaDaHIS.Model.Analysis
{
    public class Root
    {

        /// <summary>
        /// 就诊流水号
        /// </summary>
        public string caseNo { get; set; }
        /// <summary>
        /// 请求来源，默认为his
        /// </summary>
        public string source { get; set; }
        /// <summary>
        /// 医院ID
        /// </summary>
        public string hospitalId { get; set; }
        /// <summary>
        /// 病区号（住院）
        /// </summary>
        public string areaNo { get; set; }
        /// <summary>
        /// 床位号（住院）
        /// </summary>
        public string bedNo { get; set; }
        /// <summary>
        /// 就诊卡号
        /// </summary>
        public string treatCode { get; set; }
        /// <summary>
        /// 就诊类型，PTMZ-普通门诊、ZKMZ-专科门诊、ZJMZ-专家门诊、JZ-急诊、PTZY-普通住院
        /// </summary>
        public string treatType { get; set; }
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
        /// HIS服务器系统时间
        /// </summary>
        public string hisTime { get; set; }
        /// <summary>
        /// 门诊/住院标识，OP-门诊、IP-住院
        /// </summary>
        public string opIp { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public Patient patient { get; set; }
        /// <summary>
        /// 患者ID，无需传入
        /// </summary>
        public string patientId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<PrescriptionsItem> prescriptions { get; set; }

        /// <summary>
        /// 处方类型
        /// </summary>
        public string presType { get; set; }

        /// <summary>
        /// 请求ID
        /// </summary>
        public string requestId { get; set; }
    }
}
