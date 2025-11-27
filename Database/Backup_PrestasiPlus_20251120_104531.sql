-- MySQL dump 10.13  Distrib 5.7.39, for Win64 (x86_64)
--
-- Host: localhost    Database: prestasi_plus
-- ------------------------------------------------------
-- Server version	5.7.39

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Current Database: `prestasi_plus`
--

CREATE DATABASE /*!32312 IF NOT EXISTS*/ `prestasi_plus` /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci */;

USE `prestasi_plus`;

--
-- Table structure for table `hasil_topsis`
--

DROP TABLE IF EXISTS `hasil_topsis`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `hasil_topsis` (
  `id_hasil` int(11) NOT NULL AUTO_INCREMENT,
  `id_siswa` int(11) NOT NULL,
  `skor_preferensi` decimal(20,6) NOT NULL DEFAULT '0.000000',
  `ranking` int(11) NOT NULL,
  `periode` varchar(20) COLLATE utf8mb4_unicode_ci NOT NULL,
  `tanggal_hitung` date NOT NULL,
  PRIMARY KEY (`id_hasil`),
  KEY `id_siswa` (`id_siswa`),
  KEY `idx_periode` (`periode`),
  KEY `idx_ranking` (`ranking`),
  CONSTRAINT `hasil_topsis_ibfk_1` FOREIGN KEY (`id_siswa`) REFERENCES `master_siswa` (`id_siswa`) ON DELETE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=1623 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `hasil_topsis`
--

LOCK TABLES `hasil_topsis` WRITE;
/*!40000 ALTER TABLE `hasil_topsis` DISABLE KEYS */;
INSERT INTO `hasil_topsis` VALUES (1595,5,0.977944,1,'2025-11','2025-11-20'),(1596,28,0.975224,2,'2025-11','2025-11-20'),(1597,14,0.971274,3,'2025-11','2025-11-20'),(1598,9,0.970446,4,'2025-11','2025-11-20'),(1599,1,0.969207,5,'2025-11','2025-11-20'),(1600,21,0.961834,6,'2025-11','2025-11-20'),(1601,19,0.955772,7,'2025-11','2025-11-20'),(1602,20,0.955370,8,'2025-11','2025-11-20'),(1603,22,0.953768,9,'2025-11','2025-11-20'),(1604,8,0.951572,10,'2025-11','2025-11-20'),(1605,25,0.947803,11,'2025-11','2025-11-20'),(1606,7,0.947013,12,'2025-11','2025-11-20'),(1607,17,0.943084,13,'2025-11','2025-11-20'),(1608,16,0.940741,14,'2025-11','2025-11-20'),(1609,12,0.940158,15,'2025-11','2025-11-20'),(1610,13,0.939186,16,'2025-11','2025-11-20'),(1611,18,0.935899,17,'2025-11','2025-11-20'),(1612,27,0.935899,18,'2025-11','2025-11-20'),(1613,26,0.933400,19,'2025-11','2025-11-20'),(1614,6,0.931869,20,'2025-11','2025-11-20'),(1615,11,0.929392,21,'2025-11','2025-11-20'),(1616,2,0.924854,22,'2025-11','2025-11-20'),(1617,3,0.679848,23,'2025-11','2025-11-20'),(1618,15,0.580445,24,'2025-11','2025-11-20'),(1619,4,0.469137,25,'2025-11','2025-11-20'),(1620,10,0.276817,26,'2025-11','2025-11-20'),(1621,24,0.061036,27,'2025-11','2025-11-20'),(1622,23,0.052789,28,'2025-11','2025-11-20');
/*!40000 ALTER TABLE `hasil_topsis` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `master_kriteria`
--

DROP TABLE IF EXISTS `master_kriteria`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `master_kriteria` (
  `id_kriteria` int(11) NOT NULL AUTO_INCREMENT,
  `nama_kriteria` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL,
  `bobot` decimal(4,2) NOT NULL,
  `tipe` enum('Benefit','Cost') COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'Benefit',
  PRIMARY KEY (`id_kriteria`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `master_kriteria`
--

LOCK TABLES `master_kriteria` WRITE;
/*!40000 ALTER TABLE `master_kriteria` DISABLE KEYS */;
INSERT INTO `master_kriteria` VALUES (1,'Nilai Akademik',0.60,'Benefit'),(2,'Keaktifan',0.20,'Benefit'),(3,'Kedisiplin',0.20,'Benefit');
/*!40000 ALTER TABLE `master_kriteria` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `master_siswa`
--

DROP TABLE IF EXISTS `master_siswa`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `master_siswa` (
  `id_siswa` int(11) NOT NULL AUTO_INCREMENT,
  `nisn` varchar(20) COLLATE utf8mb4_unicode_ci NOT NULL,
  `nama_siswa` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `kelas` varchar(10) COLLATE utf8mb4_unicode_ci NOT NULL,
  `jurusan` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL,
  `tahun_ajaran` varchar(20) COLLATE utf8mb4_unicode_ci NOT NULL,
  PRIMARY KEY (`id_siswa`),
  UNIQUE KEY `nisn` (`nisn`),
  KEY `idx_nisn` (`nisn`),
  KEY `idx_nama` (`nama_siswa`)
) ENGINE=InnoDB AUTO_INCREMENT=30 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `master_siswa`
--

LOCK TABLES `master_siswa` WRITE;
/*!40000 ALTER TABLE `master_siswa` DISABLE KEYS */;
INSERT INTO `master_siswa` VALUES (1,'0083951908','Agiska Putri Andhini','XII','Teknologi Farmasi','2024/2025'),(2,'0074767596','Aisyah Dena','XII','Teknologi Farmasi','2024/2025'),(3,'0076537522','Arika Yunda Fazilra','XII','Teknologi Farmasi','2024/2025'),(4,'0073944797','Arin Rizki Agustin','XII','Teknologi Farmasi','2024/2025'),(5,'0075998351','Audhya Rizki Maharani Manurung','XII','Teknologi Farmasi','2024/2025'),(6,'0074103619','Auliya Wulan Dari','XII','Teknologi Farmasi','2024/2025'),(7,'0072048370','Chevy Sahira','XII','Teknologi Farmasi','2024/2025'),(8,'0063293503','Cici Sapta Aulia','XII','Teknologi Farmasi','2024/2025'),(9,'0071847426','Cut Gesya Syahrani','XII','Teknologi Farmasi','2024/2025'),(10,'0071534051','Diva Elvanza','XII','Teknologi Farmasi','2024/2025'),(11,'0076505780','Gelis Citra Pratiwi','XII','Teknologi Farmasi','2024/2025'),(12,'3083430100','Indah Lestari Purba','XII','Teknologi Farmasi','2024/2025'),(13,'0063167527','Inggiani Sandi','XII','Teknologi Farmasi','2024/2025'),(14,'0076041951','Khaliya Salsa Billa','XII','Teknologi Farmasi','2024/2025'),(15,'0076636597','Khayla Rahmadani','XII','Teknologi Farmasi','2024/2025'),(16,'0068497998','Khofifah Nastain Damanik','XII','Teknologi Farmasi','2024/2025'),(17,'0077675241','Natasya Ratu Pasa','XII','Teknologi Farmasi','2024/2025'),(18,'0065785960','Natasya Wahyu Ningsih','XII','Teknologi Farmasi','2024/2025'),(19,'0073296741','Rahma Nabila','XII','Teknologi Farmasi','2024/2025'),(20,'0076283442','Raysia Ayu Rinzani','XII','Teknologi Farmasi','2024/2025'),(21,'0078882634','Rena Amandita','XII','Teknologi Farmasi','2024/2025'),(22,'3079826361','Ririn Dwi Pratiwi','XII','Teknologi Farmasi','2024/2025'),(23,'0073773761','Serlina','XII','Teknologi Farmasi','2024/2025'),(24,'0075349756','Suci Dwianti','XII','Teknologi Farmasi','2024/2025'),(25,'0078846268','Syifa Zikriyani','XII','Teknologi Farmasi','2024/2025'),(26,'0075982220','Tri Ramadani','XII','Teknologi Farmasi','2024/2025'),(27,'0087774880','Widya Artasari','XII','Teknologi Farmasi','2024/2025'),(28,'0072244452','Zahwa Ainun Salsabila','XII','Teknologi Farmasi','2024/2025'),(29,'0083951907','Agiski Putri Andhini','XII','Teknologi Farmasi','2024/2025');
/*!40000 ALTER TABLE `master_siswa` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `penilaian_siswa`
--

DROP TABLE IF EXISTS `penilaian_siswa`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `penilaian_siswa` (
  `id_penilaian` int(11) NOT NULL AUTO_INCREMENT,
  `id_siswa` int(11) NOT NULL,
  `nilai_akademik` decimal(20,15) NOT NULL DEFAULT '0.000000000000000',
  `nilai_keaktifan` decimal(20,15) NOT NULL DEFAULT '0.000000000000000',
  `nilai_disiplin` decimal(20,15) NOT NULL DEFAULT '0.000000000000000',
  `tanggal_penilaian` date NOT NULL,
  PRIMARY KEY (`id_penilaian`),
  KEY `idx_siswa` (`id_siswa`),
  CONSTRAINT `penilaian_siswa_ibfk_1` FOREIGN KEY (`id_siswa`) REFERENCES `master_siswa` (`id_siswa`) ON DELETE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=29 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `penilaian_siswa`
--

LOCK TABLES `penilaian_siswa` WRITE;
/*!40000 ALTER TABLE `penilaian_siswa` DISABLE KEYS */;
INSERT INTO `penilaian_siswa` VALUES (1,1,88.680000000000000,100.000000000000000,100.000000000000000,'2024-11-01'),(2,2,86.430000000000000,100.000000000000000,100.000000000000000,'2024-11-01'),(3,3,87.120000000000000,68.421052630000000,68.421052630000000,'2024-11-01'),(4,4,85.510000000000000,47.368421050000000,47.368421050000000,'2024-11-01'),(5,5,89.100000000000000,100.000000000000000,100.000000000000000,'2024-11-01'),(6,6,86.800000000000000,100.000000000000000,100.000000000000000,'2024-11-01'),(7,7,87.580000000000000,100.000000000000000,100.000000000000000,'2024-11-01'),(8,8,87.810000000000000,100.000000000000000,100.000000000000000,'2024-11-01'),(9,9,88.740000000000000,100.000000000000000,100.000000000000000,'2024-11-01'),(10,10,90.130000000000000,26.315789470000000,26.315789470000000,'2024-11-01'),(11,11,86.670000000000000,100.000000000000000,100.000000000000000,'2024-11-01'),(12,12,87.230000000000000,100.000000000000000,100.000000000000000,'2024-11-01'),(13,13,87.180000000000000,100.000000000000000,100.000000000000000,'2024-11-01'),(14,14,88.780000000000000,100.000000000000000,100.000000000000000,'2024-11-01'),(15,15,88.900000000000000,57.894736840000000,57.894736840000000,'2024-11-01'),(16,16,87.260000000000000,100.000000000000000,100.000000000000000,'2024-11-01'),(17,17,87.380000000000000,100.000000000000000,100.000000000000000,'2024-11-01'),(18,18,87.010000000000000,100.000000000000000,100.000000000000000,'2024-11-01'),(19,19,88.020000000000000,100.000000000000000,100.000000000000000,'2024-11-01'),(20,20,88.000000000000000,100.000000000000000,100.000000000000000,'2024-11-01'),(21,21,88.320000000000000,100.000000000000000,100.000000000000000,'2024-11-01'),(22,22,87.920000000000000,100.000000000000000,100.000000000000000,'2024-11-01'),(23,23,88.050000000000000,0.000000000000000,0.000000000000000,'2024-11-01'),(24,24,86.980000000000000,5.263157890000000,5.263157890000000,'2024-11-01'),(25,25,87.620000000000000,100.000000000000000,100.000000000000000,'2024-11-01'),(26,26,86.880000000000000,100.000000000000000,100.000000000000000,'2024-11-01'),(27,27,87.010000000000000,100.000000000000000,100.000000000000000,'2024-11-01'),(28,28,88.970000000000000,100.000000000000000,100.000000000000000,'2024-11-01');
/*!40000 ALTER TABLE `penilaian_siswa` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `users`
--

DROP TABLE IF EXISTS `users`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `users` (
  `id_user` int(11) NOT NULL AUTO_INCREMENT,
  `username` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL,
  `password` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `role` enum('Admin','User') COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'User',
  PRIMARY KEY (`id_user`),
  UNIQUE KEY `username` (`username`),
  KEY `idx_username` (`username`)
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `users`
--

LOCK TABLES `users` WRITE;
/*!40000 ALTER TABLE `users` DISABLE KEYS */;
INSERT INTO `users` VALUES (1,'admin','12345678','Admin'),(2,'User','user123','User');
/*!40000 ALTER TABLE `users` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Temporary table structure for view `vw_hasil_ranking`
--

DROP TABLE IF EXISTS `vw_hasil_ranking`;
/*!50001 DROP VIEW IF EXISTS `vw_hasil_ranking`*/;
SET @saved_cs_client     = @@character_set_client;
SET character_set_client = utf8;
/*!50001 CREATE VIEW `vw_hasil_ranking` AS SELECT 
 1 AS `ranking`,
 1 AS `nisn`,
 1 AS `nama_siswa`,
 1 AS `kelas`,
 1 AS `jurusan`,
 1 AS `skor_preferensi`,
 1 AS `periode`,
 1 AS `tanggal_hitung`*/;
SET character_set_client = @saved_cs_client;

--
-- Temporary table structure for view `vw_siswa_lengkap`
--

DROP TABLE IF EXISTS `vw_siswa_lengkap`;
/*!50001 DROP VIEW IF EXISTS `vw_siswa_lengkap`*/;
SET @saved_cs_client     = @@character_set_client;
SET character_set_client = utf8;
/*!50001 CREATE VIEW `vw_siswa_lengkap` AS SELECT 
 1 AS `id_siswa`,
 1 AS `nisn`,
 1 AS `nama_siswa`,
 1 AS `kelas`,
 1 AS `jurusan`,
 1 AS `tahun_ajaran`,
 1 AS `nilai_akademik`,
 1 AS `nilai_keaktifan`,
 1 AS `nilai_disiplin`,
 1 AS `tanggal_penilaian`*/;
SET character_set_client = @saved_cs_client;

--
-- Current Database: `prestasi_plus`
--

USE `prestasi_plus`;

--
-- Final view structure for view `vw_hasil_ranking`
--

/*!50001 DROP VIEW IF EXISTS `vw_hasil_ranking`*/;
/*!50001 SET @saved_cs_client          = @@character_set_client */;
/*!50001 SET @saved_cs_results         = @@character_set_results */;
/*!50001 SET @saved_col_connection     = @@collation_connection */;
/*!50001 SET character_set_client      = utf8mb4 */;
/*!50001 SET character_set_results     = utf8mb4 */;
/*!50001 SET collation_connection      = utf8mb4_general_ci */;
/*!50001 CREATE ALGORITHM=UNDEFINED */
/*!50013 DEFINER=`root`@`localhost` SQL SECURITY DEFINER */
/*!50001 VIEW `vw_hasil_ranking` AS select `ht`.`ranking` AS `ranking`,`ms`.`nisn` AS `nisn`,`ms`.`nama_siswa` AS `nama_siswa`,`ms`.`kelas` AS `kelas`,`ms`.`jurusan` AS `jurusan`,`ht`.`skor_preferensi` AS `skor_preferensi`,`ht`.`periode` AS `periode`,`ht`.`tanggal_hitung` AS `tanggal_hitung` from (`hasil_topsis` `ht` join `master_siswa` `ms` on((`ht`.`id_siswa` = `ms`.`id_siswa`))) where (`ht`.`periode` = (select `hasil_topsis`.`periode` from `hasil_topsis` order by `hasil_topsis`.`tanggal_hitung` desc limit 1)) order by `ht`.`ranking` */;
/*!50001 SET character_set_client      = @saved_cs_client */;
/*!50001 SET character_set_results     = @saved_cs_results */;
/*!50001 SET collation_connection      = @saved_col_connection */;

--
-- Final view structure for view `vw_siswa_lengkap`
--

/*!50001 DROP VIEW IF EXISTS `vw_siswa_lengkap`*/;
/*!50001 SET @saved_cs_client          = @@character_set_client */;
/*!50001 SET @saved_cs_results         = @@character_set_results */;
/*!50001 SET @saved_col_connection     = @@collation_connection */;
/*!50001 SET character_set_client      = utf8mb4 */;
/*!50001 SET character_set_results     = utf8mb4 */;
/*!50001 SET collation_connection      = utf8mb4_general_ci */;
/*!50001 CREATE ALGORITHM=UNDEFINED */
/*!50013 DEFINER=`root`@`localhost` SQL SECURITY DEFINER */
/*!50001 VIEW `vw_siswa_lengkap` AS select `ms`.`id_siswa` AS `id_siswa`,`ms`.`nisn` AS `nisn`,`ms`.`nama_siswa` AS `nama_siswa`,`ms`.`kelas` AS `kelas`,`ms`.`jurusan` AS `jurusan`,`ms`.`tahun_ajaran` AS `tahun_ajaran`,`ps`.`nilai_akademik` AS `nilai_akademik`,`ps`.`nilai_keaktifan` AS `nilai_keaktifan`,`ps`.`nilai_disiplin` AS `nilai_disiplin`,`ps`.`tanggal_penilaian` AS `tanggal_penilaian` from (`master_siswa` `ms` left join `penilaian_siswa` `ps` on((`ms`.`id_siswa` = `ps`.`id_siswa`))) */;
/*!50001 SET character_set_client      = @saved_cs_client */;
/*!50001 SET character_set_results     = @saved_cs_results */;
/*!50001 SET collation_connection      = @saved_col_connection */;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2025-11-20 10:45:32
