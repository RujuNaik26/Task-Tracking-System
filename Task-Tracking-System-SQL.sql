USE [aspnet-TaskTrack-7449f90a-299c-4b46-b75a-8710b2c6b525]
GO
/****** Object:  Table [dbo].[__EFMigrationsHistory]    Script Date: 23-05-2025 10:12:42 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[__EFMigrationsHistory](
	[MigrationId] [nvarchar](150) NOT NULL,
	[ProductVersion] [nvarchar](32) NOT NULL,
 CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY CLUSTERED 
(
	[MigrationId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[AspNetRoleClaims]    Script Date: 23-05-2025 10:12:42 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AspNetRoleClaims](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[RoleId] [nvarchar](450) NOT NULL,
	[ClaimType] [nvarchar](max) NULL,
	[ClaimValue] [nvarchar](max) NULL,
 CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[AspNetRoles]    Script Date: 23-05-2025 10:12:42 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AspNetRoles](
	[Id] [nvarchar](450) NOT NULL,
	[Name] [nvarchar](256) NULL,
	[NormalizedName] [nvarchar](256) NULL,
	[ConcurrencyStamp] [nvarchar](max) NULL,
 CONSTRAINT [PK_AspNetRoles] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[AspNetUserClaims]    Script Date: 23-05-2025 10:12:42 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AspNetUserClaims](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[UserId] [nvarchar](450) NOT NULL,
	[ClaimType] [nvarchar](max) NULL,
	[ClaimValue] [nvarchar](max) NULL,
 CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[AspNetUserLogins]    Script Date: 23-05-2025 10:12:42 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AspNetUserLogins](
	[LoginProvider] [nvarchar](450) NOT NULL,
	[ProviderKey] [nvarchar](450) NOT NULL,
	[ProviderDisplayName] [nvarchar](max) NULL,
	[UserId] [nvarchar](450) NOT NULL,
 CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY CLUSTERED 
(
	[LoginProvider] ASC,
	[ProviderKey] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[AspNetUserRoles]    Script Date: 23-05-2025 10:12:42 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AspNetUserRoles](
	[UserId] [nvarchar](450) NOT NULL,
	[RoleId] [nvarchar](450) NOT NULL,
 CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY CLUSTERED 
(
	[UserId] ASC,
	[RoleId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[AspNetUsers]    Script Date: 23-05-2025 10:12:42 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AspNetUsers](
	[Id] [nvarchar](450) NOT NULL,
	[UserName] [nvarchar](256) NULL,
	[NormalizedUserName] [nvarchar](256) NULL,
	[Email] [nvarchar](256) NULL,
	[NormalizedEmail] [nvarchar](256) NULL,
	[EmailConfirmed] [bit] NOT NULL,
	[PasswordHash] [nvarchar](max) NULL,
	[SecurityStamp] [nvarchar](max) NULL,
	[ConcurrencyStamp] [nvarchar](max) NULL,
	[PhoneNumber] [nvarchar](max) NULL,
	[PhoneNumberConfirmed] [bit] NOT NULL,
	[TwoFactorEnabled] [bit] NOT NULL,
	[LockoutEnd] [datetimeoffset](7) NULL,
	[LockoutEnabled] [bit] NOT NULL,
	[AccessFailedCount] [int] NOT NULL,
	[CreatedDateTime] [datetime2](7) NOT NULL,
	[IsActive] [bit] NOT NULL,
	[ModifiedBy] [nvarchar](max) NULL,
	[ModifiedDateTime] [datetime2](7) NULL,
 CONSTRAINT [PK_AspNetUsers] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[AspNetUserTokens]    Script Date: 23-05-2025 10:12:42 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AspNetUserTokens](
	[UserId] [nvarchar](450) NOT NULL,
	[LoginProvider] [nvarchar](450) NOT NULL,
	[Name] [nvarchar](450) NOT NULL,
	[Value] [nvarchar](max) NULL,
 CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY CLUSTERED 
(
	[UserId] ASC,
	[LoginProvider] ASC,
	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TaskTable]    Script Date: 23-05-2025 10:12:42 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TaskTable](
	[TaskId] [int] IDENTITY(1,1) NOT NULL,
	[TaskTitle] [nvarchar](200) NOT NULL,
	[Description] [nvarchar](1000) NULL,
	[Priority] [nvarchar](50) NULL,
	[DueDate] [datetime2](7) NOT NULL,
	[Status] [nvarchar](50) NULL,
	[AttachmentPath] [nvarchar](500) NOT NULL,
	[IsDeleted] [bit] NOT NULL,
	[UserId] [nvarchar](500) NOT NULL,
	[CreatedBy] [nvarchar](500) NULL,
	[CreatedDateTime] [datetime2](7) NOT NULL,
	[ModifiedBy] [nvarchar](500) NULL,
	[ModifiedDateTime] [datetime2](7) NULL,
 CONSTRAINT [PK_TaskTable] PRIMARY KEY CLUSTERED 
(
	[TaskId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[AspNetUsers] ADD  DEFAULT ('0001-01-01T00:00:00.0000000') FOR [CreatedDateTime]
GO
ALTER TABLE [dbo].[AspNetUsers] ADD  DEFAULT (CONVERT([bit],(0))) FOR [IsActive]
GO
ALTER TABLE [dbo].[AspNetRoleClaims]  WITH CHECK ADD  CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY([RoleId])
REFERENCES [dbo].[AspNetRoles] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[AspNetRoleClaims] CHECK CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId]
GO
ALTER TABLE [dbo].[AspNetUserClaims]  WITH CHECK ADD  CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY([UserId])
REFERENCES [dbo].[AspNetUsers] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[AspNetUserClaims] CHECK CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId]
GO
ALTER TABLE [dbo].[AspNetUserLogins]  WITH CHECK ADD  CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY([UserId])
REFERENCES [dbo].[AspNetUsers] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[AspNetUserLogins] CHECK CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId]
GO
ALTER TABLE [dbo].[AspNetUserRoles]  WITH CHECK ADD  CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY([RoleId])
REFERENCES [dbo].[AspNetRoles] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[AspNetUserRoles] CHECK CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId]
GO
ALTER TABLE [dbo].[AspNetUserRoles]  WITH CHECK ADD  CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY([UserId])
REFERENCES [dbo].[AspNetUsers] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[AspNetUserRoles] CHECK CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId]
GO
ALTER TABLE [dbo].[AspNetUserTokens]  WITH CHECK ADD  CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY([UserId])
REFERENCES [dbo].[AspNetUsers] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[AspNetUserTokens] CHECK CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId]
GO
/****** Object:  StoredProcedure [dbo].[USP_AdminDashboardStats]    Script Date: 23-05-2025 10:12:42 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author      : Ruju Naik
-- Created Date: 21/05/2025
-- Description : Admin Dashboard Stats
-- =============================================
CREATE PROCEDURE [dbo].[USP_AdminDashboardStats]
AS
BEGIN
    SELECT
        COUNT(T.TaskId) AS TotalNoOfTask,
        COUNT(CASE WHEN T.[Status] = 'Pending' AND T.IsDeleted = 0 THEN 1 END) AS PendingTaskCount,
        COUNT(CASE WHEN T.[Status] = 'Completed' AND T.IsDeleted = 0 THEN 1 END) AS CompletedTaskCount,
        (SELECT COUNT(U.Id) FROM AspNetUsers U) AS TotalNoOfUsers
    FROM TaskTable T
    WHERE T.IsDeleted = 0;
END
GO
/****** Object:  StoredProcedure [dbo].[USP_DeleteTask]    Script Date: 23-05-2025 10:12:42 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author      : Ruju Naik
-- Created Date: 21/05/2025
-- Description : Delete Task
-- =============================================
CREATE PROCEDURE [dbo].[USP_DeleteTask]
    @TaskId     INT,
    @IsSuccess  BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    -- Initialize success flag
    SET @IsSuccess = 0;

    -- Update the task if it exists and is not already deleted
    UPDATE TaskTable
    SET IsDeleted = 1
    WHERE TaskId = @TaskId AND IsDeleted = 0;

    -- Check if the task was actually deleted
    IF @@ROWCOUNT > 0
    BEGIN
        SET @IsSuccess = 1;
    END
END
GO
/****** Object:  StoredProcedure [dbo].[USP_GetAllTasks]    Script Date: 23-05-2025 10:12:42 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author      : Ruju Naik
-- Created Date: 21/05/2025
-- Description : Manage User Access
-- =============================================
CREATE PROCEDURE [dbo].[USP_GetAllTasks]
	@UserId		NVARCHAR(200),
	@UserRole	NVARCHAR(100),
	@TaskId     INT = 0
AS
BEGIN
    SELECT 
		TaskId,TaskTitle,DueDate,[Description],[Priority],[Status],AttachmentPath,
		CreatedBy,CreatedDateTime,ModifiedBy,ModifiedDateTime,IsDeleted,UserId 
	FROM TaskTable
	WHERE IsDeleted = 0 
		AND (@UserRole = 'Admin' OR (@UserRole = 'User' AND UserId = @UserId)) 
		AND (@TaskId = 0 OR TaskId = @TaskId);
END
GO
/****** Object:  StoredProcedure [dbo].[USP_GetAllUsers]    Script Date: 23-05-2025 10:12:42 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Ruju Naik
-- Create date: 21/05/2025
-- Description:	Get All Users
-- =============================================
-- USP_GetAllUsers null,''
CREATE PROCEDURE [dbo].[USP_GetAllUsers]
(
    @IsActive   BIT = NULL,  
    @SearchTerm NVARCHAR(100) = NULL 
)
AS
BEGIN
    SET NOCOUNT ON;

	SELECT 
		u.Id AS UserId,
		--u.UserName,
		u.Email AS UserEmail,
		r.[Name] UserName,
		u.IsActive AS IsActive,
		u.ModifiedDateTime AS ModifiedDateTime,
		u.ModifiedBy AS ModifiedBy,  -- You can store this via extended properties or logs
		u.CreatedDateTime,
		r.Name UserRole
	FROM AspNetUsers u
		JOIN AspNetUserRoles ur ON u.Id = ur.UserId
		JOIN AspNetRoles r ON ur.RoleId = r.Id
	--WHERE 
	--	r.[Name] = 'User'
	--	AND (@IsActive IS NULL OR u.IsActive = @IsActive)
	--	AND (@SearchTerm IS NULL OR (
	--		u.UserName LIKE '%' + @SearchTerm + '%' OR u.Email LIKE '%' + @SearchTerm + '%'
	--	));
END
GO
/****** Object:  StoredProcedure [dbo].[USP_InsertUpdateTasks]    Script Date: 23-05-2025 10:12:42 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author      : Ruju Naik
-- Created Date: 21/05/2025
-- Description : Manage User Access
-- =============================================
CREATE PROCEDURE [dbo].[USP_InsertUpdateTasks]
	@UserId			 NVARCHAR(200),
	@UserRole		 NVARCHAR(100),
	@TaskId			 INT = 0,
	@TaskTitle		 NVARCHAR(100),
	@Description	 NVARCHAR(1000),
	@Priority		 NVARCHAR(50),
	@DueDate		 DATETIME,
	@Status			 NVARCHAR(50),
	@AttachmentPath  NVARCHAR(500),
	@IsSuccess       BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
	SET @IsSuccess = 0;

    IF @TaskId = 0
	BEGIN
	    INSERT INTO TaskTable(TaskTitle,[Status],[Priority],AttachmentPath,CreatedBy,CreatedDateTime,[Description],DueDate,IsDeleted,UserId)
		VALUES (@TaskTitle,@Status,@Priority,@AttachmentPath,@UserId,GETDATE(),@Description,@DueDate,0,@UserId);
		
		IF @@ROWCOUNT > 0
		BEGIN
		   SET @IsSuccess =1;
		END
	END
	ELSE
	BEGIN
	   UPDATE TaskTable 
	   SET 
	      TaskTitle = @TaskTitle,
		  [Status] = @Status,
		  [Priority] = @Priority,
		  AttachmentPath = @AttachmentPath,
		  [Description] = @Description,
		  DueDate = @DueDate,
		  CreatedBy = @UserId,
		  CreatedDateTime = GETDATE()
	   WHERE 
		  TaskId = @TaskId AND IsDeleted = 0;
		  
       IF @@ROWCOUNT > 0 
	   BEGIN
	      SET @IsSuccess = 1;
	   END
	END
END
GO
/****** Object:  StoredProcedure [dbo].[USP_ManageUserAccess]    Script Date: 23-05-2025 10:12:42 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author      : Ruju Naik
-- Created Date: 21/05/2025
-- Description : Manage User Access
-- =============================================
CREATE PROCEDURE [dbo].[USP_ManageUserAccess]
	@UserId		NVARCHAR(500),
	@IsActive   BIT,
	@ModifiedBy NVARCHAR(500),
	@IsSuccess  BIT OUTPUT
AS
BEGIN
	SET NOCOUNT ON;

    -- Initialize success flag
    SET @IsSuccess = 0;

    -- Update task status if not deleted
	Update AspNetUsers
	Set IsActive = @IsActive,
		ModifiedBy = @ModifiedBy,
		ModifiedDateTime = GETDATE()
	Where Id = @UserId;

    -- Check if the row was updated
    IF @@ROWCOUNT > 0
    BEGIN
        SET @IsSuccess = 1;
    END
END
GO
/****** Object:  StoredProcedure [dbo].[USP_UpdateTaskStatus]    Script Date: 23-05-2025 10:12:42 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author      : Ruju Naik
-- Created Date: 21/05/2025
-- Description : Update Task Status
-- =============================================
CREATE PROCEDURE [dbo].[USP_UpdateTaskStatus]
	@UserId			 INT,
	@UserRole		 NVARCHAR(100),
	@TaskId          INT,
	@Status          NVARCHAR(50),
	@IsSuccess  BIT OUTPUT
AS
BEGIN
	SET NOCOUNT ON;

    -- Initialize success flag
    SET @IsSuccess = 0;

    -- Update task status if not deleted
    UPDATE TaskTable 
    SET 
        [Status] = @Status,
        ModifiedBy = @UserId,
        ModifiedDateTime = GETDATE()
    WHERE 
        TaskId = @TaskId AND IsDeleted = 0;

    -- Check if the row was updated
    IF @@ROWCOUNT > 0
    BEGIN
        SET @IsSuccess = 1;
    END

END
GO
