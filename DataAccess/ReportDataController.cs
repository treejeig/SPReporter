using SPReporter.DataModel;
using SPReporter.DataModel.ReportModels;
using SPReporter.Helpers;
using System.Data;
using System.Data.SQLite;
using static SPReporter.Helpers.StaticValuesAndHelpers;

namespace SPReporter.DataAccess
{
    public class ReportDataController
    {
        DataAccessHelpers _dataAccessHelper = new DataAccessHelpers();
        SQLiteConnection _sqliteConnection = new SQLiteConnection(@"data source =|DataDirectory|\SPReporterSQlite.db");

        /// <summary>
        /// Tesellüm tablosundaki tüm kayıtları tek bir transaction içinde yenileriyle değiştirir.
        /// Herhangi bir satırda hata olursa hiçbir değişiklik kaydedilmez, eski veriler olduğu gibi kalır.
        /// </summary>
        public void ReplaceAll(List<ReportDataExcelModel> reportData)
        {
            CheckConnectionState();
            using (var transaction = _sqliteConnection.BeginTransaction())
            {
                try
                {
                    using (var deleteCommand = new SQLiteCommand("delete from report_data", _sqliteConnection, transaction))
                    {
                        deleteCommand.ExecuteNonQuery();
                    }

                    foreach (var data in reportData)
                    {
                        using (SQLiteCommand insertCommand = GenerateSQLiteCommand(data))
                        {
                            insertCommand.Transaction = transaction;
                            insertCommand.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public List<PersonalizedReportModel> GetReportDataForPersonalizedReport(int? groupNo, int? orderNo)
        {
            List<PersonalizedReportModel> reportDataList = new List<PersonalizedReportModel>();
            string query = "select * from report_data where group_no = $groupNo and order_no = $orderNo order by exit_date";
            CheckConnectionState();
            using SQLiteCommand cmd = new SQLiteCommand(query, _sqliteConnection);
            cmd.Parameters.AddWithValue("$groupNo", groupNo);
            cmd.Parameters.AddWithValue("$orderNo", orderNo);
            using (var reader = cmd.ExecuteReader())
            {
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        var reportData = ReadPersonalizedDataFromReader(reader);
                        reportDataList.Add(reportData);
                    }
                }
            }
            return reportDataList;
        }

        public List<MouseGroupWithDateReportModel> GetReportDataForMouseGroupWithDateReport(DateTime? startDate, DateTime? endDate, bool includeWeighBridge, int? weighBridgeOrder)
        {
            List<MouseGroupWithDateReportModel> reportDataList = new List<MouseGroupWithDateReportModel>();
            string query = "select rd.mouse_no, rd.weigh_bridge, sum(rd.without_tare) as without_tare_total, sum(rd.without_wastage) as without_wastage_total, count(rd.plate_no) as truck_count from report_data rd";
            if (includeWeighBridge)
            {
                query += " inner join weigh_bridge_orders wbo on wbo.weigh_bridge_name = rd.weigh_bridge";
            }
            query += " where date(rd.exit_date) >= date($startDate) and date(rd.exit_date) <= date($endDate)";
            if (includeWeighBridge)
            {
                query += " and wbo.order_value = $weighBridgeOrder";
            }
            query += " group by rd.mouse_no order by rd.mouse_no";
            CheckConnectionState();
            using SQLiteCommand cmd = new SQLiteCommand(query, _sqliteConnection);
            cmd.Parameters.AddWithValue("$startDate", startDate);
            cmd.Parameters.AddWithValue("$endDate", endDate);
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
                        var reportData = ReadMouseGroupWithDateFromReader(reader);
                        reportDataList.Add(reportData);
                    }
                }
            }
            return reportDataList;
        }

        public List<MouseSpecificReportModel> GetReportDataForMouseSpecificReport(int? mouseNo, bool includeDates, bool includeWeighBridge, DateTime? startDate, DateTime? endDate, int? weighBridgeOrder)
        {
            List<MouseSpecificReportModel> reportDataList = new List<MouseSpecificReportModel>();
            string query = "select rd.* from report_data rd";
            if (includeWeighBridge)
            {
                query += " inner join weigh_bridge_orders wbo on rd.weigh_bridge = wbo.weigh_bridge_name";
            }
            query += " where rd.mouse_no = $mouseNo";
            if (includeDates)
            {
                query += " and date(rd.exit_date) >= date($startDate) and date(rd.exit_date) <= date($endDate)";
            }
            if (includeWeighBridge)
            {
                query += " and wbo.order_value = $weighBridgeOrderValue";
            }
            query += " order by rd.exit_date";
            CheckConnectionState();
            using SQLiteCommand cmd = new SQLiteCommand(query, _sqliteConnection);
            cmd.Parameters.AddWithValue("$mouseNo", mouseNo);
            if (includeDates)
            {
                cmd.Parameters.AddWithValue("$startDate", startDate);
                cmd.Parameters.AddWithValue("$endDate", endDate);
            }
            if (includeWeighBridge)
            {
                cmd.Parameters.AddWithValue("$weighBridgeOrderValue", weighBridgeOrder);
            }
            using (var reader = cmd.ExecuteReader())
            {
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        var reportData = ReadMouseSpecificFromReader(reader);
                        reportDataList.Add(reportData);
                    }
                }
            }
            return reportDataList;
        }
        
        public List<MouseTotalFarmerReportModel> GetReportDataForMouseTotalFarmerReport(int? mouseNo, bool includeDates, bool includeWeighBridge, DateTime? startDate, DateTime? endDate, int? weighBridgeOrder)
        {
            List<MouseTotalFarmerReportModel> reportDataList = new List<MouseTotalFarmerReportModel>();
            string query = string.Empty;
            if (includeWeighBridge)
            {
                query = "select rd.mouse_no, rd.group_no, rd.order_no, rd.name_surname, f.commitment_tonnage, count(1) as truck_count, sum(rd.without_tare) as without_tare_total, sum(rd.without_wastage) as without_wastage_total, wbo.weigh_bridge_name from report_data rd";
            } 
            else
            {
                query = "select rd.mouse_no, rd.group_no, rd.order_no, rd.name_surname, f.commitment_tonnage, count(1) as truck_count, sum(rd.without_tare) as without_tare_total, sum(rd.without_wastage) as without_wastage_total, '' as weigh_bridge_name from report_data rd";
            }
            query += " inner join farmers f on rd.group_no = f.group_no and rd.order_no = f.order_no";
            if (includeWeighBridge)
            {
                query += " inner join weigh_bridge_orders wbo on rd.weigh_bridge = wbo.weigh_bridge_name";
            }
            query += " where rd.mouse_no = $mouseNo";
            if (includeDates)
            {
                query += " and date(rd.exit_date) >= date($startDate) and date(rd.exit_date) <= date($endDate)";
            }
            if (includeWeighBridge)
            {
                query += " and wbo.order_value = $weighBridgeOrderValue";
            }

            query += " group by rd.group_no, rd.order_no order by rd.group_no, rd.order_no";
            CheckConnectionState();
            using SQLiteCommand cmd = new SQLiteCommand(query, _sqliteConnection);
            cmd.Parameters.AddWithValue("$mouseNo", mouseNo);
            if (includeDates)
            {
                cmd.Parameters.AddWithValue("$startDate", startDate);
                cmd.Parameters.AddWithValue("$endDate", endDate);
            }
            if (includeWeighBridge)
            {
                cmd.Parameters.AddWithValue("$weighBridgeOrderValue", weighBridgeOrder);
            }
            using (var reader = cmd.ExecuteReader())
            {
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        var reportData = ReadMouseTotalFarmerDataFromReader(reader);
                        reportDataList.Add(reportData);
                    }
                }
            }
            return reportDataList;
        }
        
        public List<FactoryGroupNoReportModel> GetReportDataForFactoryGroupNoReport(int? groupNo)
        {
            List<FactoryGroupNoReportModel> reportDataList = new List<FactoryGroupNoReportModel>();
            string query = "select rd.group_no, rd.order_no, rd.name_surname, rd.weigh_bridge, rd.village, f.commitment_tonnage, sum(rd.without_tare) as without_tare_total, sum(rd.without_wastage) as without_wastage_total from report_data rd inner join farmers f on rd.group_no = f.group_no and rd.order_no = f.order_no where rd.group_no = $groupNo group by rd.group_no, rd.order_no order by rd.order_no";
            CheckConnectionState();
            using SQLiteCommand cmd = new SQLiteCommand(query, _sqliteConnection);
            cmd.Parameters.AddWithValue("$groupNo", groupNo);
            using (var reader = cmd.ExecuteReader())
            {
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        var reportData = ReadFactoryGroupNoFromReader(reader);
                        reportDataList.Add(reportData);
                    }
                }
            }
            return reportDataList;
        }
        
        public List<FactoryVillageReportReadModel> GetReportDataForFactoryVillageReport(bool includeDates, DateTime? startDate, DateTime? endDate)
        {
            List<FactoryVillageReportReadModel> reportDataList = new List<FactoryVillageReportReadModel>();
            string query = "select area, weigh_bridge, village, sum(without_tare) as without_tare_total, sum(without_wastage) as without_wastage_total, ((1-(sum(without_wastage)/sum(without_tare)))*100) as wastage_percentage, avg(digestion_percentage) as digestion_percentage_average from report_data rd inner join weigh_bridge_orders wbo on wbo.weigh_bridge_name = weigh_bridge";
            if (includeDates)
            {
                query += " where date(rd.exit_date) >= date($startDate) and date(rd.exit_date) <= date($endDate)";
            }
            query += " group by area, weigh_bridge, village order by wbo.order_value";
            CheckConnectionState();
            using SQLiteCommand cmd = new SQLiteCommand(query, _sqliteConnection);
            if (includeDates)
            {
                cmd.Parameters.AddWithValue("$startDate", startDate);
                cmd.Parameters.AddWithValue("$endDate", endDate);
            }
            using (var reader = cmd.ExecuteReader())
            {
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        var reportData = ReadFactoryVillageFromReader(reader);
                        reportDataList.Add(reportData);
                    }
                }
            }
            return reportDataList;
        }

        public List<FilledPunishmentLimitFarmersReportModel> GetReportDataForFilledPunishmentLimitFarmersReport(int? weighBridgeOrder, bool includeWeighBridge)
        {
            List<FilledPunishmentLimitFarmersReportModel> reportDataList = new List<FilledPunishmentLimitFarmersReportModel>();
            string query = "select f.group_no, f.order_no, f.weigh_bridge, f.village, f.name_surname, f.commitment_tonnage, (f.commitment_tonnage * $punishmentLimitRate) as punishment_limit, t.without_wastage_total from (select rd.group_no, rd.order_no, (sum(rd.without_wastage) * 0.001) as without_wastage_total from report_data rd group by rd.group_no, rd.order_no) t inner join farmers f on t.group_no = f.group_no and t.order_no = f.order_no";
            if (includeWeighBridge)
            {
                query += " inner join weigh_bridge_orders wbo on f.weigh_bridge = wbo.weigh_bridge_name";
            }

            query += " where (t.without_wastage_total) >= (f.commitment_tonnage * $punishmentLimitRate)";
            
            if (includeWeighBridge)
            {
                query += " and wbo.order_value = $weighBridgeOrder";
            }
            query += " order by f.group_no, f.order_no";
            CheckConnectionState();
            using SQLiteCommand cmd = new SQLiteCommand(query, _sqliteConnection);
            cmd.Parameters.AddWithValue("$punishmentLimitRate", _punishmentLimitRate);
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
                        var reportData = ReadFilledPunishmentLimitFarmersFromReader(reader);
                        reportDataList.Add(reportData);
                    }
                }
            }
            return reportDataList;
        }

        public List<NotFilledPunishmentLimitFarmersReportModel> GetReportDataForNotFilledPunishmentLimitFarmersReport(int? weighBridgeOrder, bool includeWeighBridge, bool includeHasDamageReport)
        {
            List<NotFilledPunishmentLimitFarmersReportModel> reportDataList = new List<NotFilledPunishmentLimitFarmersReportModel>();
            string query = "select f.group_no, f.order_no, f.weigh_bridge, f.village, f.name_surname, f.commitment_tonnage, (f.commitment_tonnage * $punishmentLimitRate) as punishment_limit, t.without_wastage_total, f.has_damage_report from (select rd.group_no, rd.order_no, (sum(rd.without_wastage) * 0.001) as without_wastage_total from report_data rd group by rd.group_no, rd.order_no) t inner join farmers f on t.group_no = f.group_no and t.order_no = f.order_no";
            if (includeWeighBridge)
            {
                query += " inner join weigh_bridge_orders wbo on f.weigh_bridge = wbo.weigh_bridge_name";
            }

            query += " where (t.without_wastage_total) < (f.commitment_tonnage * $punishmentLimitRate)";
            
            if (includeWeighBridge)
            {
                query += " and wbo.order_value = $weighBridgeOrder";
            }
            if (!includeHasDamageReport)
            {
                query += " and f.has_damage_report = 0";
            }
            query += " order by f.group_no, f.order_no";
            CheckConnectionState();
            using SQLiteCommand cmd = new SQLiteCommand(query, _sqliteConnection);
            cmd.Parameters.AddWithValue("$punishmentLimitRate", _punishmentLimitRate);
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
                        var reportData = ReadNotFilledPunishmentLimitFarmersFromReader(reader);
                        reportDataList.Add(reportData);
                    }
                }
            }
            return reportDataList;
        }

        public List<FilledCommitmentTonnageFarmersReportModel> GetReportDataForFilledCommitmentTonnageFarmersReport(int? weighBridgeOrder, bool includeWeighBridge)
        {
            List<FilledCommitmentTonnageFarmersReportModel> reportDataList = new List<FilledCommitmentTonnageFarmersReportModel>();
            string query = "select f.group_no, f.order_no, f.weigh_bridge, f.village, f.name_surname, f.commitment_tonnage, t.without_wastage_total from (select rd.group_no, rd.order_no, (sum(rd.without_wastage) * 0.001) as without_wastage_total from report_data rd group by rd.group_no, rd.order_no) t inner join farmers f on t.group_no = f.group_no and t.order_no = f.order_no";
            if (includeWeighBridge)
            {
                query += " inner join weigh_bridge_orders wbo on f.weigh_bridge = wbo.weigh_bridge_name";
            }

            query += " where (t.without_wastage_total) >= (f.commitment_tonnage)";

            if (includeWeighBridge)
            {
                query += " and wbo.order_value = $weighBridgeOrder";
            }
            query += " order by f.group_no, f.order_no";
            CheckConnectionState();
            using SQLiteCommand cmd = new SQLiteCommand(query, _sqliteConnection);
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
                        var reportData = ReadFilledCommitmentTonnageFarmersFromReader(reader);
                        reportDataList.Add(reportData);
                    }
                }
            }
            return reportDataList;
        }

        public List<string> GetWeighBridgesMissingInWeighBridgeOrders()
        {
            var weighBridges = new List<string>();
            string query = "select distinct rd.weigh_bridge from report_data rd where rd.weigh_bridge not in (select weigh_bridge_name from weigh_bridge_orders where weigh_bridge_name is not null)";
            CheckConnectionState();
            using SQLiteCommand cmd = new SQLiteCommand(query, _sqliteConnection);
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    weighBridges.Add(_dataAccessHelper.CheckAndGetNullString(reader, 0) ?? "(boş)");
                }
            }
            return weighBridges;
        }

        public List<CommitmentTonnageTotalModel> GetCommitmentTonnageTotal(CommitmentTonnageTotalTypes commitmentTonnageTotalType)
        {
            List<CommitmentTonnageTotalModel> reportDataList = new List<CommitmentTonnageTotalModel>();
            string query = string.Empty;
            switch (commitmentTonnageTotalType)
            {
                case CommitmentTonnageTotalTypes.Area:
                    query = "select area, '' as weigh_bridge, '' as village, sum(commitment_tonnage) as commitment_tonnage_total from farmers group by area";
                    break;

                case CommitmentTonnageTotalTypes.WeighBridge:
                    query = "select area, weigh_bridge, '' as village, sum(commitment_tonnage) as commitment_tonnage_total from farmers group by area, weigh_bridge";
                    break;

                case CommitmentTonnageTotalTypes.Village:
                    query = "select area, weigh_bridge, village, sum(commitment_tonnage) as commitment_tonnage_total from farmers group by area, weigh_bridge, village";
                    break;
            }
            CheckConnectionState();
            using SQLiteCommand cmd = new SQLiteCommand(query, _sqliteConnection);
            using (var reader = cmd.ExecuteReader())
            {
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        var reportData = ReadCommitmentTonnageTotalFromReader(reader, commitmentTonnageTotalType);
                        reportDataList.Add(reportData);
                    }
                }
            }
            return reportDataList;
        }

        private PersonalizedReportModel ReadPersonalizedDataFromReader(SQLiteDataReader reader)
        {
            return new PersonalizedReportModel
            {
                ReceiptNo = _dataAccessHelper.GetNullableStringFromReader(reader, "receipt_no"),
                PlateNo = _dataAccessHelper.GetNullableStringFromReader(reader, "plate_no"),
                GroupNo = _dataAccessHelper.GetNullableIntFromReader(reader, "group_no"),
                OrderNo = _dataAccessHelper.GetNullableIntFromReader(reader, "order_no"),
                NameSurname = _dataAccessHelper.GetNullableStringFromReader(reader, "name_surname"),
                ExitDate = _dataAccessHelper.GetNullableDateTimeFromReader(reader, "exit_date"),
                WithoutTare = _dataAccessHelper.GetNullableDoubleFromReader(reader, "without_tare"),
                WastagePercentage = _dataAccessHelper.GetNullableDoubleFromReader(reader, "wastage_percentage"),
                WithoutWastage = _dataAccessHelper.GetNullableDoubleFromReader(reader, "without_wastage"),
                DigestionPercentage = _dataAccessHelper.GetNullableDoubleFromReader(reader, "digestion_percentage"),
                Price = _dataAccessHelper.GetNullableDoubleFromReader(reader, "price"),
                PriceTotal = _dataAccessHelper.GetNullableDoubleFromReader(reader, "price_total"),
            };
        }

        private MouseGroupWithDateReportModel ReadMouseGroupWithDateFromReader(SQLiteDataReader reader)
        {
            return new MouseGroupWithDateReportModel
            {
                MouseNo = _dataAccessHelper.GetNullableIntFromReader(reader, "mouse_no"),
                WithoutTareTotal = _dataAccessHelper.GetNullableDoubleFromReader(reader, "without_tare_total"),
                WithoutWastageTotal = _dataAccessHelper.GetNullableDoubleFromReader(reader, "without_wastage_total"),
                TruckCount = _dataAccessHelper.GetNullableIntFromReader(reader, "truck_count"),
                WeighBridge = _dataAccessHelper.GetNullableStringFromReader(reader, "weigh_bridge")
            };
        }

        private MouseSpecificReportModel ReadMouseSpecificFromReader(SQLiteDataReader reader)
        {
            return new MouseSpecificReportModel
            {
                ReceiptNo = _dataAccessHelper.GetNullableStringFromReader(reader, "receipt_no"),
                PlateNo = _dataAccessHelper.GetNullableStringFromReader(reader, "plate_no"),
                GroupNo = _dataAccessHelper.GetNullableIntFromReader(reader, "group_no"),
                OrderNo = _dataAccessHelper.GetNullableIntFromReader(reader, "order_no"),
                NameSurname = _dataAccessHelper.GetNullableStringFromReader(reader, "name_surname"),
                ExitDate = _dataAccessHelper.GetNullableDateTimeFromReader(reader, "exit_date"),
                WithoutTare = _dataAccessHelper.GetNullableDoubleFromReader(reader, "without_tare"),
                WastagePercentage = _dataAccessHelper.GetNullableDoubleFromReader(reader, "wastage_percentage"),
                WithoutWastage = _dataAccessHelper.GetNullableDoubleFromReader(reader, "without_wastage"),
                DigestionPercentage = _dataAccessHelper.GetNullableDoubleFromReader(reader, "digestion_percentage"),
                WeighBridge = _dataAccessHelper.GetNullableStringFromReader(reader, "weigh_bridge")
            };
        }

        private MouseTotalFarmerReportModel ReadMouseTotalFarmerDataFromReader(SQLiteDataReader reader)
        {
            return new MouseTotalFarmerReportModel
            {
                MouseNo = _dataAccessHelper.GetNullableIntFromReader(reader, "mouse_no"),
                GroupNo = _dataAccessHelper.GetNullableIntFromReader(reader, "group_no"),
                OrderNo = _dataAccessHelper.GetNullableIntFromReader(reader, "order_no"),
                NameSurname = _dataAccessHelper.GetNullableStringFromReader(reader, "name_surname"),
                CommitmentTonnage = _dataAccessHelper.GetNullableDoubleFromReader(reader, "commitment_tonnage"),
                TruckCount = _dataAccessHelper.GetNullableIntFromReader(reader, "truck_count"),
                WithoutTareTotal = _dataAccessHelper.GetNullableDoubleFromReader(reader, "without_tare_total"),
                WithoutWastageTotal = _dataAccessHelper.GetNullableDoubleFromReader(reader, "without_wastage_total"),
                WeighBridgeName = _dataAccessHelper.GetNullableStringFromReader(reader, "weigh_bridge_name")
            };
        }

        private FactoryGroupNoReportModel ReadFactoryGroupNoFromReader(SQLiteDataReader reader)
        {
            return new FactoryGroupNoReportModel
            {
                GroupNo = _dataAccessHelper.GetNullableIntFromReader(reader, "group_no"),
                OrderNo = _dataAccessHelper.GetNullableIntFromReader(reader, "order_no"),
                NameSurname = _dataAccessHelper.GetNullableStringFromReader(reader, "name_surname"),
                WeighBridge = _dataAccessHelper.GetNullableStringFromReader(reader, "weigh_bridge"),
                Village = _dataAccessHelper.GetNullableStringFromReader(reader, "village"),
                CommitmentTonnage = _dataAccessHelper.GetNullableDoubleFromReader(reader, "commitment_tonnage"),
                WithoutTareTotal = _dataAccessHelper.GetNullableDoubleFromReader(reader, "without_tare_total"),
                WithoutWastageTotal = _dataAccessHelper.GetNullableDoubleFromReader(reader, "without_wastage_total")
            };
        }

        private FactoryVillageReportReadModel ReadFactoryVillageFromReader(SQLiteDataReader reader)
        {
            return new FactoryVillageReportReadModel
            {
                Area = _dataAccessHelper.GetNullableStringFromReader(reader, "area"),
                WeighBridge = _dataAccessHelper.GetNullableStringFromReader(reader, "weigh_bridge"),
                Village = _dataAccessHelper.GetNullableStringFromReader(reader, "village"),
                WithoutTareTotal = _dataAccessHelper.GetNullableDoubleFromReader(reader, "without_tare_total"),
                WithoutWastageTotal = _dataAccessHelper.GetNullableDoubleFromReader(reader, "without_wastage_total"),
                WastagePercentage = _dataAccessHelper.GetNullableDoubleFromReader(reader, "wastage_percentage"),
                DigestionPercentageAverage = _dataAccessHelper.GetNullableDoubleFromReader(reader, "digestion_percentage_average")
            };
        }

        private FilledPunishmentLimitFarmersReportModel ReadFilledPunishmentLimitFarmersFromReader(SQLiteDataReader reader)
        {
            return new FilledPunishmentLimitFarmersReportModel
            {
                GroupNo = _dataAccessHelper.GetNullableIntFromReader(reader, "group_no"),
                OrderNo = _dataAccessHelper.GetNullableIntFromReader(reader, "order_no"),
                WeighBridge = _dataAccessHelper.GetNullableStringFromReader(reader, "weigh_bridge"),
                Village = _dataAccessHelper.GetNullableStringFromReader(reader, "village"),
                NameSurname = _dataAccessHelper.GetNullableStringFromReader(reader, "name_surname"),
                CommitmentTonnage = _dataAccessHelper.GetNullableDoubleFromReader(reader, "commitment_tonnage"),
                PunishmentLimit = _dataAccessHelper.GetNullableDoubleFromReader(reader, "punishment_limit"),
                WithoutWastageTotal = _dataAccessHelper.GetNullableDoubleFromReader(reader, "without_wastage_total")
            };
        }

        private NotFilledPunishmentLimitFarmersReportModel ReadNotFilledPunishmentLimitFarmersFromReader(SQLiteDataReader reader)
        {
            return new NotFilledPunishmentLimitFarmersReportModel
            {
                GroupNo = _dataAccessHelper.GetNullableIntFromReader(reader, "group_no"),
                OrderNo = _dataAccessHelper.GetNullableIntFromReader(reader, "order_no"),
                WeighBridge = _dataAccessHelper.GetNullableStringFromReader(reader, "weigh_bridge"),
                Village = _dataAccessHelper.GetNullableStringFromReader(reader, "village"),
                NameSurname = _dataAccessHelper.GetNullableStringFromReader(reader, "name_surname"),
                CommitmentTonnage = _dataAccessHelper.GetNullableDoubleFromReader(reader, "commitment_tonnage"),
                PunishmentLimit = _dataAccessHelper.GetNullableDoubleFromReader(reader, "punishment_limit"),
                WithoutWastageTotal = _dataAccessHelper.GetNullableDoubleFromReader(reader, "without_wastage_total"),
                HasReportData = _dataAccessHelper.GetNullableIntFromReader(reader, "has_damage_report") == 1
            };
        }

        private FilledCommitmentTonnageFarmersReportModel ReadFilledCommitmentTonnageFarmersFromReader(SQLiteDataReader reader)
        {
            return new FilledCommitmentTonnageFarmersReportModel
            {
                GroupNo = _dataAccessHelper.GetNullableIntFromReader(reader, "group_no"),
                OrderNo = _dataAccessHelper.GetNullableIntFromReader(reader, "order_no"),
                WeighBridge = _dataAccessHelper.GetNullableStringFromReader(reader, "weigh_bridge"),
                Village = _dataAccessHelper.GetNullableStringFromReader(reader, "village"),
                NameSurname = _dataAccessHelper.GetNullableStringFromReader(reader, "name_surname"),
                CommitmentTonnage = _dataAccessHelper.GetNullableDoubleFromReader(reader, "commitment_tonnage"),
                WithoutWastageTotal = _dataAccessHelper.GetNullableDoubleFromReader(reader, "without_wastage_total")
            };
        }

        private CommitmentTonnageTotalModel ReadCommitmentTonnageTotalFromReader(SQLiteDataReader reader, CommitmentTonnageTotalTypes commitmentTonnageTotalType)
        {
            return new CommitmentTonnageTotalModel
            {
                CommitmentTonnageTotalType = commitmentTonnageTotalType,
                Area = _dataAccessHelper.GetNullableStringFromReader(reader, "area"),
                WeighBridge = _dataAccessHelper.GetNullableStringFromReader(reader, "weigh_bridge"),
                Village = _dataAccessHelper.GetNullableStringFromReader(reader, "village"),
                CommitmentTonnageTotal = _dataAccessHelper.GetNullableDoubleFromReader(reader, "commitment_tonnage_total")
            };
        }

        public long GetReportDataCount()
        {
            long count = 0;
            string query = "select count(1) as count from report_data";
            CheckConnectionState();
            using SQLiteCommand cmd = new SQLiteCommand(query, _sqliteConnection);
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


        private SQLiteCommand GenerateSQLiteCommand(ReportDataExcelModel reportData)
        {
            string query = "insert into report_data " +
                "(guid, receipt_no, plate_no, factory, area, weigh_bridge, village, group_no, order_no, name_surname, entry_date, exit_date, with_tare, " +
                "tare, without_tare, wastage_percentage, without_wastage, digestion_percentage, unloading_type, unloading_place, mouse_no, correction, " +
                "multiple_tare, barcode, price, price_total, is_latest)" +
                "values ($guid, $receiptNo, $plateNo, $factory, $area, $weighBridge, $village, $groupNo, $orderNo, $nameSurname, $entryDate, $exitDate, " +
                "$withTare, $tare, $withoutTare, $wastagePercentage, $withoutWastage, $digestionPercentage, $unloadingType, $unloadingPlace, $mouseNo, " +
                "$correction, $multipleTare, $barcode, $price, $priceTotal, $isLatest)";

            SQLiteCommand cmd = new SQLiteCommand(query, _sqliteConnection);
            cmd.Parameters.AddWithValue("$guid", Guid.NewGuid().ToString());
            cmd.Parameters.AddWithValue("$receiptNo", reportData.ReceiptNo);
            cmd.Parameters.AddWithValue("$plateNo", reportData.PlateNo);
            cmd.Parameters.AddWithValue("$factory", reportData.Factory);
            cmd.Parameters.AddWithValue("$area", reportData.Area);
            cmd.Parameters.AddWithValue("$weighBridge", reportData.WeighBridge);
            cmd.Parameters.AddWithValue("$village", reportData.Village);
            cmd.Parameters.AddWithValue("$groupNo", reportData.GroupNo);
            cmd.Parameters.AddWithValue("$orderNo", reportData.OrderNo);
            cmd.Parameters.AddWithValue("$nameSurname", reportData.NameSurname);
            cmd.Parameters.AddWithValue("$entryDate", reportData.EntryDate);
            cmd.Parameters.AddWithValue("$exitDate", reportData.ExitDate);
            cmd.Parameters.AddWithValue("$withTare", reportData.WithTare);
            cmd.Parameters.AddWithValue("$tare", reportData.Tare);
            cmd.Parameters.AddWithValue("$withoutTare", reportData.WithoutTare);
            cmd.Parameters.AddWithValue("$wastagePercentage", reportData.WastagePercentage);
            cmd.Parameters.AddWithValue("$withoutWastage", reportData.WithoutWastage);
            cmd.Parameters.AddWithValue("$digestionPercentage", reportData.DigestionPercentage);
            cmd.Parameters.AddWithValue("$unloadingType", reportData.UnloadingType);
            cmd.Parameters.AddWithValue("$unloadingPlace", reportData.UnloadingPlace);
            cmd.Parameters.AddWithValue("$mouseNo", reportData.MouseNo);
            cmd.Parameters.AddWithValue("$correction", reportData.Correction);
            cmd.Parameters.AddWithValue("$multipleTare", reportData.MultipleTare);
            cmd.Parameters.AddWithValue("$barcode", reportData.Barcode);
            cmd.Parameters.AddWithValue("$price", reportData.Price);
            cmd.Parameters.AddWithValue("$priceTotal", reportData.PriceTotal);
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
