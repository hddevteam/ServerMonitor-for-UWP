using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServerMonitor.DAO;
using ServerMonitor.SiteDb;
using ServerMonitor.Models;
using SQLite.Net;
using SQLite.Net.Platform.WinRT;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace TestServerMonitor.TestDAO
{
    [TestClass]
    public class TestContactDAO
    {
        //实例化测试对象
        private ContactDAOImpl contactDAO = new ContactDAOImpl();
        private List<ContactModel> lc;

        [AssemblyInitialize]
        /// <param name="testContext"></param>
        public static void InitDatabase(TestContext testContext)
        {
            DBInit db = DataBaseControlImpl.Instance;
            db.InitDB("test.sqlite");
        }

        [TestMethod]
        [TestInitialize]
        public void Init()//测试之前操作
        {
            SQLiteConnection conn = new SQLiteConnection(new SQLitePlatformWinRT(), DataBaseControlImpl.DBPath);

            //添加数据
            lc = new List<ContactModel>
            {
                new ContactModel
                {
                    Contact_name = "Tom",
                    Contact_email = "1@qq.com",
                    SiteId = 1,
                },

                new ContactModel
                {
                    Contact_name = "Rain",
                    Contact_email = "2@qq.com",
                    SiteId = 2,
                },

                new ContactModel
                {
                    Contact_name = "Jerry",
                    Contact_email = "3@qq.com",
                    SiteId = 3,
                }
            };  
        }

        /// <summary>
        /// 测试InsertOneContact方法
        /// 用例说明：
        /// </summary>
        [TestMethod]
        public void TestInsertOneContact()
        {
            int result = -1;
            result = contactDAO.InsertOneContact(lc[0]);

            Assert.AreNotEqual(-1, result);
        }


        /// <summary>
        /// 测试DeleteOneContact方法
        /// 用例说明：
        /// </summary>
        [TestMethod]
        public void TestDeleteOneContact()
        {
            int result = -1;
            int contactId = 2;
            result = contactDAO.DeleteOneContact(contactId);

            Assert.AreNotEqual(-1, result);
        }


        /// <summary>
        /// 测试UpdateContact方法
        /// 用例说明：
        /// </summary>
        [TestMethod]
        public void TestUpdateContact()
        {
            int result = -1;

            contactDAO.InsertOneContact(lc[2]);
            lc[2].Contact_email = "111@qq.com";
            result = contactDAO.UpdateContact(lc[2]);
            Assert.AreNotEqual(-1, result);
            Assert.AreEqual("111@qq.com", contactDAO.GetContactBySiteId(3)[0].Contact_email);


            int contactID = contactDAO.GetContactBySiteId(3)[0].Id;
            result = contactDAO.DeleteOneContact(contactID);
            Assert.AreNotEqual(-1, result);
        }

        /// <summary>
        /// 测试GetContactBySiteId方法
        /// 用例说明：
        /// </summary>
        [TestMethod]
        public void TestGetContactBySiteId()
        {
            int siteID = 1;
            List<ContactModel> contactList = contactDAO.GetContactBySiteId(siteID);

            Assert.IsNotNull(contactList);
            Assert.AreEqual("1@qq.com", contactList[0].Contact_email);
        }

        /// <summary>
        /// 测试GetAllContact方法
        /// 用例说明:
        /// </summary>
        [TestMethod]
        public void TestGetAllContact()
        {
            Assert.AreEqual(0, contactDAO.GetAllContact().Count());
        }
    }
}
