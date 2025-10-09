using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class shop : System.Web.UI.Page
{
    PagedDataSource pg;
    SqlDataAdapter da;
    SqlConnection conn;
    int row, i, p;
    protected void Page_Load(object sender, EventArgs e)
    {
        displayProduct();
    }
    void getcon()
    {
        string s = ConfigurationManager.ConnectionStrings["constr"].ConnectionString;
        conn = new SqlConnection(s);
        conn.Open();
    }
    void displayProduct()
    {
        getcon();
        da = new SqlDataAdapter("SELECT * from Products", conn);
        DataSet ds = new DataSet();
        da.Fill(ds);

        row = ds.Tables[0].Rows.Count;
        pg = new PagedDataSource();

        pg.AllowPaging = true;
        pg.PageSize = 1;
        pg.CurrentPageIndex = Convert.ToInt32(ViewState["Id"]);
        pg.DataSource = ds.Tables[0].DefaultView;
        lnk_prev.Enabled = !pg.IsFirstPage;
        lnk_nxt.Enabled = !pg.IsLastPage;
        dataList1.DataSource = pg;
        dataList1.DataBind();
        

    }

    protected void btn_nxt_Click(object sender, EventArgs e)
    {
        int currentPage =Convert.ToInt32(ViewState["Id"]);
        currentPage++;
        ViewState["Id"] = currentPage;
        displayProduct();
    }

    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        int currentpage = Convert.ToInt32(ViewState["Id"]);
        currentpage--;
        ViewState["Id"] = currentpage;
        displayProduct();
    }

    protected void LinkButton2_Click(object sender, EventArgs e)
    {
        int currentpage = Convert.ToInt32(ViewState["Id"]);
        currentpage++;
        ViewState["Id"] = currentpage;
        displayProduct();
    }

    protected void dataList1_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void DataList1_ItemCommand(object source, DataListCommandEventArgs e)
    {
        if (e.CommandName == "cmd_view")
        {
            int id = Convert.ToInt16(e.CommandArgument);
            Response.Redirect("viewDetail.aspx?id=" + id);
        }
    }
}