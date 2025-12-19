using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace YiXiangJiaDaHIS
{
    public class SQL
    {
        /// <summary>
        /// 获取门诊科室列表
        /// </summary>
        public static string getDeptList = @"
SELECT
	d.CODE AS dept_code,
	d.NAME AS dept_name 
FROM
	hospital_department d 
WHERE
	d.hospital_id = '{0}'
order by d.CODE
";

		/// <summary>
		/// 获取就诊类型列表
		/// </summary>
        public static string getJZLXList = @"
SELECT
	'PTMZ' AS jzlx_code,
	'普通门诊' AS jzlx_name 
FROM
DUAL UNION ALL
SELECT
	'ZKMZ' AS jzlx_code,
	'专科门诊' AS jzlx_name 
FROM
DUAL UNION ALL
SELECT
	'ZJMZ' AS jzlx_code,
	'专家门诊' AS jzlx_name 
FROM
DUAL UNION ALL
SELECT
	'JZ' AS jzlx_code,
	'急诊' AS jzlx_name 
FROM
DUAL UNION ALL
SELECT
	'PTZY' AS jzlx_code,
	'普通住院' AS jzlx_name 
FROM
DUAL
";

		/// <summary>
		/// 获取性别列表
		/// </summary>
		public static string getSexList = @"
SELECT
	'MALE' AS sex_code,
	'男' AS sex_name 
FROM
DUAL UNION ALL
SELECT
	'FEMALE' AS sex_code,
	'女' AS sex_name 
FROM
DUAL
";

		//adviceType 医嘱类型 0-临时医嘱，1-长期医嘱，2-即刻医嘱，3-取药医嘱，4-自备药长期，5-自备药即刻，29-长期嘱托，30-临时嘱托，99-其他
		/// <summary>
		/// 获取医嘱类型（新增）列表
		/// </summary>
		public static string getAdviceTypeList = @"
SELECT
	'0' AS AdviceType_code,
	'临时医嘱' AS AdviceType_name 
FROM
DUAL UNION ALL
SELECT
	'1' AS AdviceType_code,
	'长期医嘱' AS AdviceType_name 
FROM
DUAL
UNION ALL
SELECT
	'2' AS AdviceType_code,
	'即刻医嘱' AS AdviceType_name 
FROM
DUAL
UNION ALL
SELECT
	'3' AS AdviceType_code,
	'取药医嘱' AS AdviceType_name 
FROM
DUAL
UNION ALL
SELECT
	'4' AS AdviceType_code,
	'自备药长期' AS AdviceType_name 
FROM
DUAL
UNION ALL
SELECT
	'5' AS AdviceType_code,
	'自备药即刻' AS AdviceType_name 
FROM
DUAL
UNION ALL
SELECT
	'29' AS AdviceType_code,
	'长期嘱托' AS AdviceType_name 
FROM
DUAL
UNION ALL
SELECT
	'30' AS AdviceType_code,
	'临时嘱托' AS AdviceType_name 
FROM
DUAL
UNION ALL
SELECT
	'99' AS AdviceType_code,
	'其他' AS AdviceType_name 
FROM
DUAL
";


		/// <summary>
		/// 获取职级列表
		/// </summary>
		public static string getLevelList = @"
SELECT
	'01' AS level_code,
	'主治医师' AS level_name 
FROM
DUAL UNION ALL
SELECT
	'02' AS level_code,
	'副主任医师' AS level_name 
FROM
DUAL UNION ALL
SELECT
	'03' AS level_code,
	'主任医师' AS level_name 
FROM
DUAL
";

		/// <summary>
		/// 获取医生列表
		/// </summary>
		public static string getDocList = @"
SELECT
	e.CODE AS emp_code,
	e.NAME AS emp_name 
FROM
	hospital_employee e 
WHERE
	e.hospital_id = '{0}'
";

		/// <summary>
		/// 获取频次列表
		/// </summary>
		public static string getFreqList = @"
SELECT
	f.CODE AS freq_code,
	f.NAME AS freq_name 
FROM
	hospital_frequency f 
WHERE
	f.hospital_id = '{0}'
";

		/// <summary>
		/// 获取给药途径列表
		/// </summary>
		public static string getUsageList = @"
SELECT
	u.CODE AS use_code,
	u.NAME AS use_name 
FROM
	hospital_usage u 
WHERE
	u.hospital_id = '{0}'
";

		/// <summary>
		/// 获取药房列表
		/// </summary>
		public static string getPharmacyList = @"
SELECT
	p.CODE AS pharmacy_code,
	p.NAME AS pharmacy_name 
FROM
	hospital_pharmacy p 
WHERE
	p.hospital_id = '{0}'
";

		/// <summary>
		/// 获取慢性病类型列表
		/// </summary>
		public static string getManBingTypeList = @"
SELECT
	'0' AS Man_code,
	'正常' AS Man_name 
FROM
DUAL UNION ALL
SELECT
	'1' AS Man_code,
	'慢性病' AS Man_name 
FROM
DUAL
";

		/// <summary>
		/// 获取ICD10编码
		/// </summary>
		public static string getICD10List = @"
SELECT
	d.icd_code AS 诊断编码,
	d.NAME AS 诊断名称,
	d.spell as 拼音码
FROM
	hospital_diagnose d 
WHERE
	d.hospital_id = '{0}'
";

		/// <summary>
		/// 获取诊断类型列表
		/// </summary>
		public static string getDiagnoseType = @"
SELECT
	'ICD10' AS type_code,
	'IDC10诊断' AS type_name 
FROM
DUAL UNION ALL
SELECT
	'STATUS' AS type_code,
	'病生理诊断' AS type_name 
FROM
DUAL UNION ALL
SELECT
	'OTHER' AS type_code,
	'其他' AS type_name 
FROM
DUAL
";

		/// <summary>
		/// 获取病生理诊断
		/// </summary>
		public static string getBingShengLiDiagnose = @"
SELECT
	'0' AS 诊断编码,
	'妊娠期' AS 诊断名称,
	'RCQ' AS 拼音码 
FROM
DUAL UNION ALL
SELECT
	'1' AS 诊断编码,
	'哺乳期' AS 诊断名称,
	'BRQ' AS 拼音码 
FROM
DUAL UNION ALL
SELECT
	'2' AS 诊断编码,
	'肝功能不全' AS 诊断名称,
	'GGNBQ' AS 拼音码 
FROM
DUAL UNION ALL
SELECT
	'3' AS 诊断编码,
	'肾功能不全' AS 诊断名称,
	'SGNBQ' AS 拼音码 
FROM
DUAL UNION ALL
SELECT
	'4' AS 诊断编码,
	'肝功能严重不全' AS 诊断名称,
	'GGNYZBQ' AS 拼音码 
FROM
DUAL UNION ALL
SELECT
	'5' AS 诊断编码,
	'肾功能严重不全' AS 诊断名称,
	'SGNYZBQ' AS 拼音码 
FROM
DUAL

";

		/// <summary>
		/// 药品信息
		/// </summary>
		public static string getDrugList = @"
SELECT
	m.CODE AS 药品编码,
	m.NAME AS 药品名称,
	m.specification AS 规格,
	m.dosage_num AS 剂量数,
	m.dosage_unit AS 剂量单位,
	m.pack_unit AS 包装单位,
	m.spell as 拼音码,
	'' AS 医保编号 
FROM
	hospital_medicine m 
WHERE
	m.hospital_id = '{0}'
";



        #region  Oracle语句

        /// <summary>
        /// 获取门诊科室列表
        /// </summary>
        public static string getDeptListOracle = @"
SELECT
	d.CODE AS dept_code,
	d.NAME AS dept_name 
FROM
	hospital_department d 
WHERE
	d.hospital_id = '{0}'
order by d.CODE
";

        /// <summary>
        /// 获取就诊类型列表
        /// </summary>
        public static string getJZLXListOracle = @"
SELECT
	'PTMZ' AS jzlx_code,
	'普通门诊' AS jzlx_name 
FROM
DUAL UNION ALL
SELECT
	'ZKMZ' AS jzlx_code,
	'专科门诊' AS jzlx_name 
FROM
DUAL UNION ALL
SELECT
	'ZJMZ' AS jzlx_code,
	'专家门诊' AS jzlx_name 
FROM
DUAL UNION ALL
SELECT
	'JZ' AS jzlx_code,
	'急诊' AS jzlx_name 
FROM
DUAL UNION ALL
SELECT
	'PTZY' AS jzlx_code,
	'普通住院' AS jzlx_name 
FROM
DUAL
";

        /// <summary>
        /// 获取性别列表
        /// </summary>
        public static string getSexListOracle = @"
SELECT
	'MALE' AS sex_code,
	'男' AS sex_name 
FROM
DUAL UNION ALL
SELECT
	'FEMALE' AS sex_code,
	'女' AS sex_name 
FROM
DUAL
";

        //adviceType 医嘱类型 0-临时医嘱，1-长期医嘱，2-即刻医嘱，3-取药医嘱，4-自备药长期，5-自备药即刻，29-长期嘱托，30-临时嘱托，99-其他
        /// <summary>
        /// 获取医嘱类型（新增）列表
        /// </summary>
        public static string getAdviceTypeListOracle = @"
SELECT
	'0' AS AdviceType_code,
	'临时医嘱' AS AdviceType_name 
FROM
DUAL UNION ALL
SELECT
	'1' AS AdviceType_code,
	'长期医嘱' AS AdviceType_name 
FROM
DUAL
UNION ALL
SELECT
	'2' AS AdviceType_code,
	'即刻医嘱' AS AdviceType_name 
FROM
DUAL
UNION ALL
SELECT
	'3' AS AdviceType_code,
	'取药医嘱' AS AdviceType_name 
FROM
DUAL
UNION ALL
SELECT
	'4' AS AdviceType_code,
	'自备药长期' AS AdviceType_name 
FROM
DUAL
UNION ALL
SELECT
	'5' AS AdviceType_code,
	'自备药即刻' AS AdviceType_name 
FROM
DUAL
UNION ALL
SELECT
	'29' AS AdviceType_code,
	'长期嘱托' AS AdviceType_name 
FROM
DUAL
UNION ALL
SELECT
	'30' AS AdviceType_code,
	'临时嘱托' AS AdviceType_name 
FROM
DUAL
UNION ALL
SELECT
	'99' AS AdviceType_code,
	'其他' AS AdviceType_name 
FROM
DUAL
";


        /// <summary>
        /// 获取职级列表
        /// </summary>
        public static string getLevelListOracle = @"
SELECT
	'01' AS level_code,
	'主治医师' AS level_name 
FROM
DUAL UNION ALL
SELECT
	'02' AS level_code,
	'副主任医师' AS level_name 
FROM
DUAL UNION ALL
SELECT
	'03' AS level_code,
	'主任医师' AS level_name 
FROM
DUAL
";

        /// <summary>
        /// 获取医生列表
        /// </summary>
        public static string getDocListOracle = @"
SELECT
	e.CODE AS emp_code,
	e.NAME AS emp_name 
FROM
	hospital_employee e 
WHERE
	e.hospital_id = '{0}'
";

        /// <summary>
        /// 获取频次列表
        /// </summary>
        public static string getFreqListOracle = @"
SELECT
	f.CODE AS freq_code,
	f.NAME AS freq_name 
FROM
	hospital_frequency f 
WHERE
	f.hospital_id = '{0}'
";

        /// <summary>
        /// 获取给药途径列表
        /// </summary>
        public static string getUsageListOracle = @"
SELECT
	u.CODE AS use_code,
	u.NAME AS use_name 
FROM
	hospital_usage u 
WHERE
	u.hospital_id = '{0}'
";

        /// <summary>
        /// 获取药房列表
        /// </summary>
        public static string getPharmacyListOracle = @"
SELECT
	p.CODE AS pharmacy_code,
	p.NAME AS pharmacy_name 
FROM
	hospital_pharmacy p 
WHERE
	p.hospital_id = '{0}'
";

        /// <summary>
        /// 获取慢性病类型列表
        /// </summary>
        public static string getManBingTypeListOracle = @"
SELECT
	'0' AS Man_code,
	'正常' AS Man_name 
FROM
DUAL UNION ALL
SELECT
	'1' AS Man_code,
	'慢性病' AS Man_name 
FROM
DUAL
";

        /// <summary>
        /// 获取ICD10编码
        /// </summary>
        public static string getICD10ListOracle = @"
SELECT
	d.icd_code AS 诊断编码,
	d.NAME AS 诊断名称,
	d.spell as 拼音码
FROM
	hospital_diagnose d 
WHERE
	d.hospital_id = '{0}'
";

        /// <summary>
        /// 获取诊断类型列表
        /// </summary>
        public static string getDiagnoseTypeOracle = @"
SELECT
	'ICD10' AS type_code,
	'IDC10诊断' AS type_name 
FROM
DUAL UNION ALL
SELECT
	'STATUS' AS type_code,
	'病生理诊断' AS type_name 
FROM
DUAL UNION ALL
SELECT
	'OTHER' AS type_code,
	'其他' AS type_name 
FROM
DUAL
";

        /// <summary>
        /// 获取病生理诊断
        /// </summary>
        public static string getBingShengLiDiagnoseOracle = @"
SELECT
	'0' AS 诊断编码,
	'妊娠期' AS 诊断名称,
	'RCQ' AS 拼音码 
FROM
DUAL UNION ALL
SELECT
	'1' AS 诊断编码,
	'哺乳期' AS 诊断名称,
	'BRQ' AS 拼音码 
FROM
DUAL UNION ALL
SELECT
	'2' AS 诊断编码,
	'肝功能不全' AS 诊断名称,
	'GGNBQ' AS 拼音码 
FROM
DUAL UNION ALL
SELECT
	'3' AS 诊断编码,
	'肾功能不全' AS 诊断名称,
	'SGNBQ' AS 拼音码 
FROM
DUAL UNION ALL
SELECT
	'4' AS 诊断编码,
	'肝功能严重不全' AS 诊断名称,
	'GGNYZBQ' AS 拼音码 
FROM
DUAL UNION ALL
SELECT
	'5' AS 诊断编码,
	'肾功能严重不全' AS 诊断名称,
	'SGNYZBQ' AS 拼音码 
FROM
DUAL

";

        /// <summary>
        /// 药品信息
        /// </summary>
        public static string getDrugListOracle = @"
SELECT
	m.CODE AS 药品编码,
	m.NAME AS 药品名称,
	m.specification AS 规格,
	m.dosage_num AS 剂量数,
	m.dosage_unit AS 剂量单位,
	m.pack_unit AS 包装单位,
	m.spell as 拼音码,
	'' AS 医保编号 
FROM
	hospital_medicine m 
WHERE
	m.hospital_id = '{0}'
";

        #endregion


    }


}
