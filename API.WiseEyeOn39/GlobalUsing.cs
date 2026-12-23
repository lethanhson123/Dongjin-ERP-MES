global using Microsoft.AspNetCore.Mvc;
global using Microsoft.AspNetCore.Mvc.ApiExplorer;
global using Microsoft.Extensions.Options;
global using Microsoft.OpenApi.Models;
global using Microsoft.AspNetCore.Mvc.Versioning;
global using Microsoft.AspNetCore.Http.Extensions;

global using Swashbuckle.AspNetCore.SwaggerGen;
global using Newtonsoft.Json;

global using WiseEyeOn39.API;
global using WiseEyeOn39.API.Controllers.v1;
global using WiseEyeOn39.Service;
global using WiseEyeOn39.Service.Interface;
global using WiseEyeOn39.Repository;
global using WiseEyeOn39.Repository.Interface;
global using WiseEyeOn39.Service.Model;


global using WiseEyeOn39.Data.Model;
global using Helper;
global using OfficeOpenXml.Style;
global using OfficeOpenXml;

global using System.IO;
global using System.Net;
global using System.Text;
global using System.Reflection;

global using System.Xml.Linq;
global using System.Data;

global using Microsoft.AspNetCore.Authentication.JwtBearer;
global using Microsoft.IdentityModel.Tokens;
global using Microsoft.AspNetCore.Authorization;
global using Microsoft.AspNetCore.Http.Features;

global using DocumentFormat.OpenXml.Packaging;
global using OpenXmlPowerTools;
global using Microsoft.EntityFrameworkCore;