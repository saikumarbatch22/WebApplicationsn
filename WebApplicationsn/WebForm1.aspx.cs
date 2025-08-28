using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplicationsn
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Write("Welcome to ASP.net");
            lbluser.Text = "Welcome to My Class";
            //  Response.Write(): here response is one of the asp.net
           //predefined object and write is predefined member method of 
           //response object.
           //this method will print the given message with in a page.
            /*
             * ASP.NET will support various directive like below/
             * 1)page
             * 2)Master
             * 3)Control
             * 4)Register
             * 5)Assembly
             * 6)Cache and so on...
             * Every directive will support asp.net page execution.
             * Directive code we have to write  with in the 
             * .aspx code windows in the top .
             * Every directive name should prefix with "@"/
             * Every directive name shoule enclosed with delimeters 
             * <%Page..... %>
             * Every directive will support various attributes.
             * 
             * pAge: it is one of the asp.net important directive .
             * This directive by default we are getting aspx file.
             * This directive  is having 2 important attributes.
             * 1)Langauge
             * 2)code behind.
             * Language: attribute is represented .net langauge which are using 
             * within the concern webpage business logic.
             * codebehind attributes is represnted concenrn web page class file name.
             * 
             * ASP.net will support 3 type of controls.
             * 1)ASP.net server controls.
             * 2)Validation server Controls
             * 3)HTML Controls
             * 
             * ASP.NET SERVER CONTROLS:
             * BY DEFAULT THESE CONTROLS ARE SERVER SIDE CONTROLS BECAUSE 
             * THESE CONTROLS WILL EXECUTE WITHIN THE WEB SERVER.
             * EX:FOR ASP.NET SERVER CONTROLS
             * TEXTBOX,LABELMBUTTON....
             * SYNTAX FOR SERVERSIDE CONTROLS"
             * <TAGPREFIX:TAGNAME ID=<"ID OF THE CONTROL"> RUNAT="SERVER"></TAGPREDOX:TAGNAME>
             * 
             * <asp:TextBox id="txtUser" runat="server"></asp:TextBox>
             * 
             * Validation Server Controls:
             * These controls are server side controls, because thses controls code also will
             * execute within the web server.
             * using these controls we can implement valiadtion in 
             * ASP.NET
             * ex:
             * For validation server controls==>
             * 1)Requiredfield validator
             * 2)Regular expression validator
             * 3)Range validator
             * 4)Compare validator
             * 5)Custom Validator
             * 6)Validation Summary
             * using thses we can implement server side validation.
             * <tagprefix:validatornamr Id="Idof the validator>" runat="server" errormessage="some message"/>
             * 
             * HTML Controls:
             * ASP.net supports traditional html controls.
             * HTML controls are by default client side controls because these controls code will
             * execute within the web browser.
             * if you want to convert HTMl controls as serverside controls we can
             * convert addign on attribute like runat="server"
             * with this attribute convern control will treat as server side controle
             * 
             * For Every control we have collection of events, but among these events one event will
             * be recognised as the default event like
             * for button default event is we have click event
             * for textbox we have textchanged
             * for dropdown we have selectedindexchanged
             * for checkbox we have checkedchange
             * so if we want to generate the event we need to double click 
             * on button concern code display in aspx.cs
             * protected void button1_click()
             * {
             * 
             * }
             * here button1 is control and click is event.
             * 
             * Default event of web page is load event
             * 
             * LoadEvent:
             * This event will execute when the web page is loading.
             * 
             * 
             * ASP.NET SERVER CONTROLS:
             * Label:
             * using label control we can display welcome messages as well as we can
             * use this control to describe about other controls.
             * 
             * Properties:
             * ID:it is representing the object name of the concern control class .
             * it will give th uniqueness to concern control among collection of controls within
             * that web page.
             * Text:This property is represnting the text of the label control.
             * 
             */

        }

        protected void btnFore_Click(object sender, EventArgs e)
        {
            lbluser.ForeColor = System.Drawing.Color.Blue;
            //System.Drawing is a Base Class Library namespace
            //color.blue is a predefined memeber strucutre which was
            //defined with in system.drawing bcl
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            lbluser.ForeColor = System.Drawing.Color.Red;
        }
    }
}