USE [PaxRyan]
GO

/****** Object:  Table [dbo].[TestStatistics]    Script Date: 8/12/2025 11:49:03 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[TestStatistics](
	[StepId] [int] IDENTITY(1,1) NOT NULL,
	[TestId] [int] NULL,
	[StepName] [varchar](255) NULL,
	[StepNumber] [int] NULL,
	[TimeToComplete] [time](7) NULL,
	[BytesReceived] [int] NULL,
	[BytesSent] [int] NULL,
	[Error] [varchar](255) NULL,
PRIMARY KEY CLUSTERED 
(
	[StepId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[TestStatistics]  WITH CHECK ADD FOREIGN KEY([TestId])
REFERENCES [dbo].[Tests] ([TestId])
GO


