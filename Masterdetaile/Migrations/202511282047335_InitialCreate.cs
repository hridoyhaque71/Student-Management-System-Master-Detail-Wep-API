namespace Masterdetaile.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Classes",
                c => new
                    {
                        ClassID = c.Int(nullable: false, identity: true),
                        ClassName = c.String(),
                        Section = c.String(),
                        School_SchoolID = c.Int(),
                    })
                .PrimaryKey(t => t.ClassID)
                .ForeignKey("dbo.Schools", t => t.School_SchoolID)
                .Index(t => t.School_SchoolID);
            
            CreateTable(
                "dbo.Students",
                c => new
                    {
                        StudentID = c.Int(nullable: false, identity: true),
                        StudentName = c.String(),
                        Roll = c.Int(nullable: false),
                        Age = c.Int(nullable: false),
                        StudentImage = c.String(),
                        ClassID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.StudentID)
                .ForeignKey("dbo.Classes", t => t.ClassID, cascadeDelete: true)
                .Index(t => t.ClassID);
            
            CreateTable(
                "dbo.StudentDetailes",
                c => new
                    {
                        StudentDetailesId = c.Int(nullable: false, identity: true),
                        SchoolId = c.Int(nullable: false),
                        StudentId = c.Int(nullable: false),
                        ClassId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.StudentDetailesId)
                .ForeignKey("dbo.Students", t => t.StudentId, cascadeDelete: true)
                .Index(t => t.StudentId);
            
            CreateTable(
                "dbo.Schools",
                c => new
                    {
                        SchoolID = c.Int(nullable: false, identity: true),
                        SchoolName = c.String(),
                        Address = c.String(),
                    })
                .PrimaryKey(t => t.SchoolID);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Classes", "School_SchoolID", "dbo.Schools");
            DropForeignKey("dbo.StudentDetailes", "StudentId", "dbo.Students");
            DropForeignKey("dbo.Students", "ClassID", "dbo.Classes");
            DropIndex("dbo.StudentDetailes", new[] { "StudentId" });
            DropIndex("dbo.Students", new[] { "ClassID" });
            DropIndex("dbo.Classes", new[] { "School_SchoolID" });
            DropTable("dbo.Schools");
            DropTable("dbo.StudentDetailes");
            DropTable("dbo.Students");
            DropTable("dbo.Classes");
        }
    }
}
