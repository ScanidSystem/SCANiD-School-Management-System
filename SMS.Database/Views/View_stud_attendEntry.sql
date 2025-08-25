
CREATE VIEW [dbo].[View_stud_attendEntry]
AS
SELECT        dbo.studentmaster.CARDID, dbo.studentmaster.STD, dbo.studentmaster.DIV, dbo.studentmaster.ROLLNO, dbo.studentmaster.SHIFTNAME, dbo.studentmaster.fullname, dbo.AttendanceEntry.Date1, dbo.AttendanceEntry.InTime, 
                         dbo.SchoolMaster.SchoolName, dbo.SchoolMaster.Address, dbo.SchoolMaster.logopath, dbo.ShiftMaster.SpanIntime, dbo.ShiftMaster.GraceInTime, dbo.ShiftMaster.EndTime, dbo.studentmaster.sms, 
                         dbo.studentmaster.MOBILE, dbo.studentmaster.contact2, dbo.SchoolMaster.ShortName, dbo.studentmaster.GRNO, dbo.studentmaster.academicyear
FROM            dbo.studentmaster INNER JOIN
                         dbo.AttendanceEntry ON dbo.studentmaster.CARDID = dbo.AttendanceEntry.CardID INNER JOIN
                         dbo.ShiftMaster ON dbo.studentmaster.SHIFTNAME = dbo.ShiftMaster.ShiftName CROSS JOIN
                         dbo.SchoolMaster

GO

EXEC sys.sp_addextendedproperty @name=N'MS_DiagramPane1', @value=N'[0E232FF0-B466-11cf-A24F-00AA00A3EFFF, 1.00]
Begin DesignProperties = 
   Begin PaneConfigurations = 
      Begin PaneConfiguration = 0
         NumPanes = 4
         Configuration = "(H (1[65] 4[5] 2[15] 3) )"
      End
      Begin PaneConfiguration = 1
         NumPanes = 3
         Configuration = "(H (1 [50] 4 [25] 3))"
      End
      Begin PaneConfiguration = 2
         NumPanes = 3
         Configuration = "(H (1 [50] 2 [25] 3))"
      End
      Begin PaneConfiguration = 3
         NumPanes = 3
         Configuration = "(H (4 [30] 2 [40] 3))"
      End
      Begin PaneConfiguration = 4
         NumPanes = 2
         Configuration = "(H (1 [56] 3))"
      End
      Begin PaneConfiguration = 5
         NumPanes = 2
         Configuration = "(H (2 [66] 3))"
      End
      Begin PaneConfiguration = 6
         NumPanes = 2
         Configuration = "(H (4 [50] 3))"
      End
      Begin PaneConfiguration = 7
         NumPanes = 1
         Configuration = "(V (3))"
      End
      Begin PaneConfiguration = 8
         NumPanes = 3
         Configuration = "(H (1[56] 4[18] 2) )"
      End
      Begin PaneConfiguration = 9
         NumPanes = 2
         Configuration = "(H (1 [75] 4))"
      End
      Begin PaneConfiguration = 10
         NumPanes = 2
         Configuration = "(H (1[66] 2) )"
      End
      Begin PaneConfiguration = 11
         NumPanes = 2
         Configuration = "(H (4 [60] 2))"
      End
      Begin PaneConfiguration = 12
         NumPanes = 1
         Configuration = "(H (1) )"
      End
      Begin PaneConfiguration = 13
         NumPanes = 1
         Configuration = "(V (4))"
      End
      Begin PaneConfiguration = 14
         NumPanes = 1
         Configuration = "(V (2))"
      End
      ActivePaneConfig = 0
   End
   Begin DiagramPane = 
      Begin Origin = 
         Top = 0
         Left = 0
      End
      Begin Tables = 
         Begin Table = "studentmaster"
            Begin Extent = 
               Top = 6
               Left = 38
               Bottom = 331
               Right = 210
            End
            DisplayFlags = 280
            TopColumn = 51
         End
         Begin Table = "AttendanceEntry"
            Begin Extent = 
               Top = 11
               Left = 324
               Bottom = 140
               Right = 494
            End
            DisplayFlags = 280
            TopColumn = 0
         End
         Begin Table = "ShiftMaster"
            Begin Extent = 
               Top = 172
               Left = 296
               Bottom = 301
               Right = 466
            End
            DisplayFlags = 280
            TopColumn = 0
         End
         Begin Table = "SchoolMaster"
            Begin Extent = 
               Top = 134
               Left = 490
               Bottom = 263
               Right = 667
            End
            DisplayFlags = 280
            TopColumn = 17
         End
      End
   End
   Begin SQLPane = 
   End
   Begin DataPane = 
      Begin ParameterDefaults = ""
      End
      Begin ColumnWidths = 10
         Width = 284
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
      End
   End
   Begin CriteriaPane = 
      Begin ColumnWidths = 11
         Column = 1440
         Alias = 900
         Table = 1170
         Output = 720
         Append = 1400
         NewValue = 1170
         SortType = 1350
         SortOrder = 1410
         GroupBy = 1350
         Filter = 1350
         Or = 1350
   ' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'View_stud_attendEntry'
GO

EXEC sys.sp_addextendedproperty @name=N'MS_DiagramPane2', @value=N'      Or = 1350
         Or = 1350
      End
   End
End
' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'View_stud_attendEntry'
GO

EXEC sys.sp_addextendedproperty @name=N'MS_DiagramPaneCount', @value=2 , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'View_stud_attendEntry'
GO


