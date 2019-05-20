using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Helpers;

namespace OpenData.Helpers
{
	/// <summary>
	/// https://stackoverflow.com/questions/20071245/how-to-add-integrity-check-e-g-hmac-to-the-validateantiforgerytokenattribute
	/// CSRF防範
	/// </summary>
	public class CSRFHelper : IAntiForgeryAdditionalDataProvider
	{
		
		//public class UserAgentAntiForgeryAdditionalDataProvider 
		//{
			public string GetAdditionalData(HttpContextBase context)
			{
				return GenerateToken(context);
			}

			public bool ValidateAdditionalData(HttpContextBase context, string additionalData)
			{
				return string.Equals(GenerateToken(context), additionalData, StringComparison.Ordinal);
			}

			private string GenerateToken(HttpContextBase context)
			{
				return context.Request.UserAgent; //DON'T DO THIS IN PRODUCTION
			}
		//}
	}
}