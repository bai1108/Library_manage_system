# 基于虹膜识别的图书管理系统

这是一个用 C# WinForms 和 SQL Server 开发的课程设计。管理员录入读者和馆藏，使用 Irising 虹膜设备为读者注册模板。读者在首页通过虹膜识别登录后，可以查询馆藏、借出、归还和续借图书，并查看自己的借阅记录。

## 主要功能

| 使用角色 | 功能 |
| --- | --- |
| 读者 | 虹膜识别登录，按图书编号查询，办理借出、归还和续借，查看借阅状态 |
| 管理员 | 账号登录，维护读者档案和馆藏，为读者注册或删除虹膜模板 |
| 管理员 | 按读者编号或借出日期查询记录，查看借阅次数、已归还数量、累计续借次数和当前超期数量 |
| 管理员 | 设置借阅上限、借阅期限、续借上限和续借延长天数 |

每个图书编号对应一本可借的馆藏。读者续借时，程序会检查应还时间和续借次数。建库脚本默认设置为每人最多同时借 5 本，借期 30 天，最多续借 1 次，每次延长 30 天。

## 开发环境

- Windows、Visual Studio 2015、.NET Framework 4.5.2
- SQL Server 2016，使用 Windows 身份验证
- Irising SDK、虹膜设备驱动和 USB 虹膜采集设备
- 工程以 x86 编译，窗体通过 ActiveX 控件调用虹膜 SDK

## 工程目录

| 文件 | 用途 |
| --- | --- |
| [Library_manage_system.sln](Library_manage_system.sln) | Visual Studio 解决方案 |
| [StartForm.cs](Library_manage_system/StartForm.cs) | 首页设备连接、模板加载和读者识别登录 |
| [ManagerLoginForm.cs](Library_manage_system/ManagerLoginForm.cs) | 管理员账号登录 |
| [ManagerForm.cs](Library_manage_system/ManagerForm.cs) | 读者和馆藏管理、虹膜注册、借阅查询和系统设置 |
| [ReaderForm.cs](Library_manage_system/ReaderForm.cs) | 读者信息、图书查询和借还续借 |
| [Library.dbml](Library_manage_system/Library.dbml) | LINQ to SQL 数据表映射 |
| [DBService.cs](Library_manage_system/DBService.cs) | 虹膜模板的参数化 SQL 查询和写入 |
| [CreateLibraryManagement.sql](Database/CreateLibraryManagement.sql) | 创建数据库、数据表和默认借阅设置 |

## 首次运行

1. 安装 Irising SDK 和设备驱动，连接虹膜采集设备。
2. 在 SQL Server Management Studio 中连接目标实例，执行 [建库脚本](Database/CreateLibraryManagement.sql)。脚本会创建 `LibraryManagement` 数据库。如果本机已有对应数据库，可直接使用。
3. 确认 [App.config](Library_manage_system/App.config) 中的服务器名称。默认连接 `localhost` 上的 `LibraryManagement`，使用当前 Windows 账号。
4. 在 SSMS 中打开 `LibraryManagement → 表 → dbo.Administrators`，选择“编辑前 200 行”，给 `UserName` 和 `Password` 填入本机演示账号和密码。建库脚本只初始化借阅设置，管理员账号需要自行添加。
5. 用 Visual Studio 打开 [解决方案](Library_manage_system.sln)，编译并运行。

## 操作流程

1. 从首页点击“管理员入口”，登录后在“读者管理”和“图书管理”录入资料。
2. 在“虹膜注册”页点击“连接设备”，查询并选中读者，再点击“采集并注册”。注册回调将左右眼模板分别保存到该读者的虹膜记录。
3. 返回首页，点击“连接设备”和“开始识别”。程序把数据库中的模板加载到 SDK，识别回调返回匹配结果后，打开对应读者的界面。离开使用虹膜控件的窗体时，程序释放设备。
4. 在读者界面输入图书编号查询，或从自己的借阅列表中选择图书，再办理借出、归还或续借。管理员可在“借阅查询”页查看记录。

## 数据库

| 表名 | 保存内容 |
| --- | --- |
| `Readers` | 读者编号、姓名和班级 |
| `ReaderIris` | 读者对应的 SDK 注册编号、左右眼模板和注册时间 |
| `Books` | 图书编号、书名、作者、出版社和馆藏位置 |
| `BorrowRecords` | 借出、应还、归还时间和续借次数 |
| `Administrators` | 管理员账号和密码 |
| `BorrowSettings` | 借阅册数、借期、续借次数和延长天数 |
