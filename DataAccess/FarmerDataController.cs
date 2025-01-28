using SPReporter.DataModel;
using SPReporter.DataModel.ReportModels;
using SPReporter.Helpers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SPReporter.Helpers.StaticValuesAndHelpers;

namespace SPReporter.DataAccess
{
    public class FarmerDataController
    {
        DataAccessHelpers _dataAccessHelper = new DataAccessHelpers();
        SQLiteConnection _sqliteConnection = new SQLiteConnection(@"data source =|DataDirectory|\SPReporterSQlite.db");

        public bool BulkInsert(List<FarmerDataExcelModel> farmerData, int tryCount)
        {
            List<FarmerDataExcelModel> errorList = new List<FarmerDataExcelModel>();
            List<FarmerDataReportDataMappingModel> farmerDataReportDataMappings = GetFarmerDataReportDataMappings();
            if (tryCount < 3)
            {
                CheckConnectionState();
                foreach (var farmer in farmerData)
                {
                    farmer.WeighBridge = MapFarmerDataReportData(farmerDataReportDataMappings, farmer.WeighBridge, MappingTypes.WeighBridge);
                    farmer.Village = MapFarmerDataReportData(farmerDataReportDataMappings, farmer.Village, MappingTypes.Village);
                    SQLiteCommand sqliteComment = GenerateSQLiteCommand(farmer);
                    int result = sqliteComment.ExecuteNonQuery();
                    if (result == 1)
                    {
                        continue;
                    }
                    else
                    {
                        errorList.Add(farmer);
                    }
                }
                if (errorList.Count > 0)
                {
                    BulkInsert(errorList, ++tryCount);
                }
            }

            return errorList.Count == 0;
            
        }

        public long GetFarmerCount(int? weighBridgeOrder = 0, bool includeWeighBridge = false)
        {
            long count = 0;
            string query = "select count(1) as count from farmers f";
            if (includeWeighBridge)
            {
                query += " inner join weigh_bridge_orders wbo on f.weigh_bridge = wbo.weigh_bridge_name where wbo.order_value = $weighBridgeOrder";
            }
            CheckConnectionState();
            SQLiteCommand cmd = new SQLiteCommand(query, _sqliteConnection);
            if (includeWeighBridge)
            {
                cmd.Parameters.AddWithValue("$weighBridgeOrder", weighBridgeOrder);
            }
            using (var reader = cmd.ExecuteReader())
            {
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        count = _dataAccessHelper.GetLongFromReader(reader, "count");
                    }
                }
            }
            return count;
        }

        public bool UpdateIsLatestFlag()
        {
            string query = "update farmers set is_latest = 0";

            CheckConnectionState();
            SQLiteCommand cmd = new SQLiteCommand(query, _sqliteConnection);
            int result = cmd.ExecuteNonQuery();
            if (result == 0)
            {
                return false;
            }
            return true;
        }

        public bool DeleteWithCondition(string whereClause)
        {
            string query = $"delete from farmers where {whereClause}";

            CheckConnectionState();
            SQLiteCommand cmd = new SQLiteCommand(query, _sqliteConnection);
            int result = cmd.ExecuteNonQuery();
            if(result == 0)
            {
                return false;
            }
            return true;
        }

        public FarmerDataExcelModel GetFarmerWithGroupAndOrderNo(int? groupNo, int? orderNo)
        {
            FarmerDataExcelModel farmer = new FarmerDataExcelModel();
            string query = $"select * from farmers where group_no = $groupNo and order_no = $orderNo and is_latest = $isLatest";

            CheckConnectionState();
            SQLiteCommand cmd = new SQLiteCommand(query ,_sqliteConnection);
            cmd.Parameters.AddWithValue("$groupNo", groupNo);
            cmd.Parameters.AddWithValue("$orderNo", orderNo);
            cmd.Parameters.AddWithValue("$isLatest", 1);
            using (var reader = cmd.ExecuteReader())
            {
                if(reader.HasRows)
                {
                    while (reader.Read())
                    {
                        farmer = ReadFarmerDataFromReader(reader);
                    }
                }
            }
            return farmer;
        }

        public List<DidNotDeliveredFarmerReportModel> GetReportDataForDidNotDeliveredFarmersReport(int? weighBridgeOrder, bool includeWeighBridge, bool includeHasDamageReport)
        {
            List<DidNotDeliveredFarmerReportModel> reportDataList = new List<DidNotDeliveredFarmerReportModel>();
            string query = "select f.* from farmers f left join report_data rd on f.group_no = rd.group_no and f.order_no = rd.order_no";
            if (includeWeighBridge)
            {
                query += " inner join weigh_bridge_orders wbo on f.weigh_bridge = wbo.weigh_bridge_name";
            }
            query += " where rd.receipt_no is null";
            if (includeWeighBridge)
            {
                query += " and wbo.order_value = $weighBridgeOrder";
            }
            if(!includeHasDamageReport)
            {
                query += " and f.has_damage_report = 0";
            }
            query += " order by f.group_no, f.order_no";
            CheckConnectionState();
            SQLiteCommand cmd = new SQLiteCommand(query, _sqliteConnection);
            if (includeWeighBridge)
            {
                cmd.Parameters.AddWithValue("$weighBridgeOrder", weighBridgeOrder);
            }
            using (var reader = cmd.ExecuteReader())
            {
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        var reportData = ReadDidNotDeliveredFarmerDataFromReader(reader);
                        reportDataList.Add(reportData);
                    }
                }
            }
            return reportDataList;
        }

        public List<DidNotDeliveredFarmerReportModel> GetReportDataForHasDamageReportFarmersReport(int? weighBridgeOrder, bool includeWeighBridge)
        {
            List<DidNotDeliveredFarmerReportModel> reportDataList = new List<DidNotDeliveredFarmerReportModel>();
            string query = "select f.* from farmers f";
            if (includeWeighBridge)
            {
                query += " inner join weigh_bridge_orders wbo on f.weigh_bridge = wbo.weigh_bridge_name";
            }
            query += " where f.has_damage_report = 1";
            if (includeWeighBridge)
            {
                query += " and wbo.order_value = $weighBridgeOrder";
            }
            query += " order by f.group_no, f.order_no";
            CheckConnectionState();
            SQLiteCommand cmd = new SQLiteCommand(query, _sqliteConnection);
            if (includeWeighBridge)
            {
                cmd.Parameters.AddWithValue("$weighBridgeOrder", weighBridgeOrder);
            }
            using (var reader = cmd.ExecuteReader())
            {
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        var reportData = ReadDidNotDeliveredFarmerDataFromReader(reader);
                        reportDataList.Add(reportData);
                    }
                }
            }
            return reportDataList;
        }

        public List<FactoryCompareReportModel> GetReportDataForFactoryCompareReport(string? identityNo, bool includeIdentityNo)
        {
            List<FactoryCompareReportModel> reportDataList = new List<FactoryCompareReportModel>();
            string query = "select t2.identity_no, t2.group_no, t2.order_no, t2.name_surname, t2.weigh_bridge, t2.village, t2.commitment_tonnage, t2.without_tare_total, " +
                            "iif(t2.without_tare_total = 0, 0, (1-(t2.without_wastage_total/t2.without_tare_total))*100) as wastage_percentage, " +
                            "t2.digestion_percentage_average, t2.without_wastage_total, t2.punishment_limit, " +
                            "iif((t2.punishment_limit - (t2.without_wastage_total/1000)) < 0, 0, (t2.punishment_limit - (t2.without_wastage_total/1000))) as left_to_punishment_limit " +
                            "from " +
                            "( " +
                            "select " +
                            "f.identity_no, f.group_no, f.order_no, f.name_surname, f.weigh_bridge, f.village, f.commitment_tonnage ," +
                            "iif(sum(rd.without_tare) is null, 0, sum(rd.without_tare)) as without_tare_total, " +
                            "iif(sum(rd.without_wastage) is null, 0, sum(rd.without_wastage)) as without_wastage_total, " +
                            "iif(avg(rd.digestion_percentage) is null, 0, avg(rd.digestion_percentage)) as digestion_percentage_average, " +
                            "f.commitment_tonnage * 0.9 as punishment_limit " +
                            "from " +
                            "( " +
                            "select identity_no from farmers " +
                            "group by identity_no " +
                            "having count(1) > 1 " +
                            ") t1 " +
                            "inner join farmers f on f.identity_no = t1.identity_no " +
                            "left join report_data rd on rd.group_no = f.group_no and rd.order_no = f.order_no " +
                            "group by f.group_no, f.order_no " +
                            ") t2 ";
            if (includeIdentityNo)
            {
                query += " where t2.identity_no = $identityNo ";
            }
            
            query += " order by t2.identity_no ";
            CheckConnectionState();
            SQLiteCommand cmd = new SQLiteCommand(query, _sqliteConnection);
            if (includeIdentityNo)
            {
                cmd.Parameters.AddWithValue("identityNo", identityNo);
            }
            using (var reader = cmd.ExecuteReader())
            {
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        var reportData = ReadFactoryCompareDataFromReader(reader);
                        reportDataList.Add(reportData);
                    }
                }
            }
            return reportDataList;
        }

        private List<FarmerDataReportDataMappingModel> GetFarmerDataReportDataMappings()
        {
            List<FarmerDataReportDataMappingModel> farmerDataReportDataMappings = new List<FarmerDataReportDataMappingModel>();
            string query = "select * from farmer_data_report_data_mappings";
            CheckConnectionState();
            SQLiteCommand cmd = new SQLiteCommand(query, _sqliteConnection);
            using (var reader = cmd.ExecuteReader())
            {
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        var farmerDataReportDataMapping = ReadFarmerDataReportDataMappingFromReader(reader);
                        farmerDataReportDataMappings.Add(farmerDataReportDataMapping);
                    }
                }
            }
            return farmerDataReportDataMappings;

        }

        private FarmerDataExcelModel ReadFarmerDataFromReader(SQLiteDataReader reader)
        {
            return new FarmerDataExcelModel
            {
                Period = _dataAccessHelper.GetNullableStringFromReader(reader, "period"),
                Factory = _dataAccessHelper.GetNullableStringFromReader(reader, "factory"),
                Area = _dataAccessHelper.GetNullableStringFromReader(reader, "area"),
                WeighBridge = _dataAccessHelper.GetNullableStringFromReader(reader, "weigh_bridge"),
                Village = _dataAccessHelper.GetNullableStringFromReader(reader, "village"),
                GroupNo = _dataAccessHelper.GetNullableIntFromReader(reader, "group_no"),
                OrderNo = _dataAccessHelper.GetNullableIntFromReader(reader, "order_no"),
                IdentityNo = _dataAccessHelper.GetNullableStringFromReader(reader, "identity_no"),
                NameSurname = _dataAccessHelper.GetNullableStringFromReader(reader, "name_surname"),
                CommitmentTonnage = _dataAccessHelper.GetNullableDoubleFromReader(reader, "commitment_tonnage"),
                Gender = _dataAccessHelper.GetNullableStringFromReader(reader, "gender"),
                FatherName = _dataAccessHelper.GetNullableStringFromReader(reader, "father_name"),
                BirthDate = _dataAccessHelper.GetNullableDateTimeFromReader(reader, "birth_date"),
                BirthPlace = _dataAccessHelper.GetNullableStringFromReader(reader, "birth_place"),
                IBAN = _dataAccessHelper.GetNullableStringFromReader(reader, "iban"),
                Bank = _dataAccessHelper.GetNullableStringFromReader(reader, "bank"),
                AccountNo = _dataAccessHelper.GetNullableStringFromReader(reader, "account_no"),
                Phone1 = _dataAccessHelper.GetNullableStringFromReader(reader, "phone_1"),
                Phone2 = _dataAccessHelper.GetNullableStringFromReader(reader, "phone_2"),
                Explanation = _dataAccessHelper.GetNullableStringFromReader(reader, "explanation"),
                HasDamageReport = _dataAccessHelper.GetNullableIntFromReader(reader, "has_damage_report") == 1
            };
        }

        private DidNotDeliveredFarmerReportModel ReadDidNotDeliveredFarmerDataFromReader(SQLiteDataReader reader)
        {
            return new DidNotDeliveredFarmerReportModel
            {
                WeighBridge = _dataAccessHelper.GetNullableStringFromReader(reader, "weigh_bridge"),
                Village = _dataAccessHelper.GetNullableStringFromReader(reader, "village"),
                GroupNo = _dataAccessHelper.GetNullableIntFromReader(reader, "group_no"),
                OrderNo = _dataAccessHelper.GetNullableIntFromReader(reader, "order_no"),
                NameSurname = _dataAccessHelper.GetNullableStringFromReader(reader, "name_surname"),
                CommitmentTonnage = _dataAccessHelper.GetNullableDoubleFromReader(reader, "commitment_tonnage"),
                HasDamageReport = _dataAccessHelper.GetNullableIntFromReader(reader, "has_damage_report") == 1
            };
        }

        private FactoryCompareReportModel ReadFactoryCompareDataFromReader(SQLiteDataReader reader)
        {
            return new FactoryCompareReportModel
            {
                IdentityNo = _dataAccessHelper.GetNullableStringFromReader(reader, "identity_no"),
                GroupNo = _dataAccessHelper.GetNullableIntFromReader(reader, "group_no"),
                OrderNo = _dataAccessHelper.GetNullableIntFromReader(reader, "order_no"),
                NameSurname = _dataAccessHelper.GetNullableStringFromReader(reader, "name_surname"),
                WeighBridge = _dataAccessHelper.GetNullableStringFromReader(reader, "weigh_bridge"),
                Village = _dataAccessHelper.GetNullableStringFromReader(reader, "village"),
                CommitmentTonnage = _dataAccessHelper.GetNullableDoubleFromReader(reader, "commitment_tonnage"),
                WithoutTareTotal = _dataAccessHelper.GetNullableDoubleFromReader(reader, "without_tare_total"),
                WastagePercentage = _dataAccessHelper.GetNullableDoubleFromReader(reader, "wastage_percentage"),
                DigestionPercentageAverage = _dataAccessHelper.GetNullableDoubleFromReader(reader, "digestion_percentage_average"),
                WithoutWastageTotal = _dataAccessHelper.GetNullableDoubleFromReader(reader, "without_wastage_total"),
                PunishmentLimit = _dataAccessHelper.GetNullableDoubleFromReader(reader, "punishment_limit"),
                LeftToPunishmentLimit = _dataAccessHelper.GetNullableDoubleFromReader(reader, "left_to_punishment_limit")
            };
        }

        private FarmerDataReportDataMappingModel ReadFarmerDataReportDataMappingFromReader(SQLiteDataReader reader)
        {
            return new FarmerDataReportDataMappingModel
            {
                FarmerDataValue = _dataAccessHelper.GetNullableStringFromReader(reader, "farmer_data_value"),
                ReportDataValue = _dataAccessHelper.GetNullableStringFromReader(reader, "report_data_value"),
                MappingType = MappingTypes.TryParse(_dataAccessHelper.GetNullableStringFromReader(reader, "mapping_type"), out MappingTypes mappingTypeResult) ? mappingTypeResult : MappingTypes.None
            };
        }

        private string? MapFarmerDataReportData(List<FarmerDataReportDataMappingModel> farmerDataReportDataMappings, string? farmerDataValue, MappingTypes mappingType)
        {
            var mapping = farmerDataReportDataMappings.Where(x => StringsAreSame(x.FarmerDataValue,farmerDataValue) && x.MappingType == mappingType);
            return mapping.Any() ? mapping.First().ReportDataValue : farmerDataValue;
        }

        private SQLiteCommand GenerateSQLiteCommand(FarmerDataExcelModel farmer)
        {
            string query = "insert into farmers " +
                "(guid, period, factory, area, weigh_bridge, village, group_no, order_no, identity_no, name_surname, commitment_tonnage, gender, father_name, birth_date, birth_place, iban, bank, account_no, phone_1, phone_2, explanation, has_damage_report, is_latest)" +
                "values ($guid, $period, $factory, $area, $weighBridge, $village, $groupNo, $orderNo, $identityNo, $nameSurname, $commitmentTonnage, $gender, $fatherName, $birthDate, $birthPlace, $iban, $bank, $accountNo, $phone1, $phone2, $explanation, $hasDamageReport, $isLatest)";

            SQLiteCommand cmd = new SQLiteCommand(query, _sqliteConnection);
            cmd.Parameters.AddWithValue("$guid", Guid.NewGuid().ToString());
            cmd.Parameters.AddWithValue("$period", farmer.Period);
            cmd.Parameters.AddWithValue("$factory", farmer.Factory);
            cmd.Parameters.AddWithValue("$area", farmer.Area);
            cmd.Parameters.AddWithValue("$weighBridge", farmer.WeighBridge);
            cmd.Parameters.AddWithValue("$village", farmer.Village);
            cmd.Parameters.AddWithValue("$groupNo", farmer.GroupNo);
            cmd.Parameters.AddWithValue("$orderNo", farmer.OrderNo);
            cmd.Parameters.AddWithValue("$identityNo", farmer.IdentityNo);
            cmd.Parameters.AddWithValue("$nameSurname", farmer.NameSurname);
            cmd.Parameters.AddWithValue("$commitmentTonnage", farmer.CommitmentTonnage);
            cmd.Parameters.AddWithValue("$gender", farmer.Gender);
            cmd.Parameters.AddWithValue("$fatherName", farmer.FatherName);
            cmd.Parameters.AddWithValue("$birthDate", farmer.BirthDate);
            cmd.Parameters.AddWithValue("$birthPlace", farmer.BirthPlace);
            cmd.Parameters.AddWithValue("$iban", farmer.IBAN);
            cmd.Parameters.AddWithValue("$bank", farmer.Bank);
            cmd.Parameters.AddWithValue("$accountNo", farmer.AccountNo);
            cmd.Parameters.AddWithValue("$phone1", farmer.Phone1);
            cmd.Parameters.AddWithValue("$phone2", farmer.Phone2);
            cmd.Parameters.AddWithValue("$explanation", farmer.Explanation);
            cmd.Parameters.AddWithValue("$hasDamageReport", farmer.HasDamageReport ? 1 : 0);
            cmd.Parameters.AddWithValue("$isLatest", 1);
            return cmd;
        }

        private void CheckConnectionState()
        {
            if (_sqliteConnection.State != ConnectionState.Open)
            {
                _sqliteConnection.Open();
            }
        }
    }
}
