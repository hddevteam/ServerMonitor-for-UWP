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
                },

                new ContactModel
                {
                    Contact_name = "Rain",
                    Contact_email = "2@qq.com",
                },

                new ContactModel
                {
                    Contact_name = "Jerry",
                    Contact_email = "3@qq.com",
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
            ContactModel contact = new ContactModel();
            contact.Contact_name = "Tom";
            contact.Contact_email = "2@qq.com";

            int result = -1;
            result = contactDAO.UpdateContact(contact);

            Assert.AreNotEqual(-1, result);
        }

        /// <summary>
        /// 测试GetContactBySiteId方法
        /// 用例说明：
        /// </summary>
        [TestMethod]
        public void TestGetContactBySiteId()
        {
            int siteID = 0;
            List<ContactModel> contactList = contactDAO.GetContactBySiteId(siteID);

            Assert.IsNotNull(contactList);
        }

        /// <summary>
        /// 测试GetAllContact方法
        /// 用例说明:
        /// </summary>
        [TestMethod]
        public void TestGetAllContact()
        {
            Assert.IsNotNull(contactDAO.GetAllContact());
        }
    }
}
