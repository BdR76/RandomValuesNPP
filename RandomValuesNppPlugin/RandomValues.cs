using Kbg.NppPluginNET;
using Kbg.NppPluginNET.Tools;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;

namespace RandomValuesNppPlugin
{
    class RandomValues
    {
        public static String Generate()
        {
            // get settings
            var list = GetRandomValueColumns();
            var outputtype = Main.settings.GenerateType;
            var amount = Main.settings.GenerateAmount;

            // generate values
            StringBuilder sb = new StringBuilder();

            switch (outputtype)
            {
                case 0: // Comma separated(CSV)
                    GenerateCSV(sb, list, amount, ',');
                    break;
                case 1: // Tab separated
                    GenerateCSV(sb, list, amount, '\t');
                    break;
                case 2: // Semi - colon separated
                    GenerateCSV(sb, list, amount, ';');
                    break;
                case 3: // SQL
                    GenerateSQL(sb, list, amount);
                    break;
                case 4: // XML
                    GenerateXML(sb, list, amount);
                    break;
                case 5: // JSON
                    GenerateJSON(sb, list, amount);
                    break;
            }

            return sb.ToString();
        }

        private static List<RandomValue> GetRandomValueColumns()
        {
            var list = new List<RandomValue>();
            for (var i = 1; i <= 30; i++)
            {
                String def = "";

                // I know this code is ugly, please submit PR if you know how to store a List<string> as a settings-list using the current Settings/SettingsBase
                if (i == 1) def = Main.settings.GenerateCol01;
                if (i == 2) def = Main.settings.GenerateCol02;
                if (i == 3) def = Main.settings.GenerateCol03;
                if (i == 4) def = Main.settings.GenerateCol04;
                if (i == 5) def = Main.settings.GenerateCol05;
                if (i == 6) def = Main.settings.GenerateCol06;
                if (i == 7) def = Main.settings.GenerateCol07;
                if (i == 8) def = Main.settings.GenerateCol08;
                if (i == 9) def = Main.settings.GenerateCol09;
                if (i == 10) def = Main.settings.GenerateCol10;

                if (i == 11) def = Main.settings.GenerateCol11;
                if (i == 12) def = Main.settings.GenerateCol12;
                if (i == 13) def = Main.settings.GenerateCol13;
                if (i == 14) def = Main.settings.GenerateCol14;
                if (i == 15) def = Main.settings.GenerateCol15;
                if (i == 16) def = Main.settings.GenerateCol16;
                if (i == 17) def = Main.settings.GenerateCol17;
                if (i == 18) def = Main.settings.GenerateCol18;
                if (i == 19) def = Main.settings.GenerateCol19;
                if (i == 20) def = Main.settings.GenerateCol20;

                if (i == 21) def = Main.settings.GenerateCol21;
                if (i == 22) def = Main.settings.GenerateCol22;
                if (i == 23) def = Main.settings.GenerateCol23;
                if (i == 24) def = Main.settings.GenerateCol24;
                if (i == 25) def = Main.settings.GenerateCol25;
                if (i == 26) def = Main.settings.GenerateCol26;
                if (i == 27) def = Main.settings.GenerateCol27;
                if (i == 28) def = Main.settings.GenerateCol28;
                if (i == 29) def = Main.settings.GenerateCol29;
                if (i == 30) def = Main.settings.GenerateCol30;

                if (def != "")
                {
                    list.Add(new RandomValue(def));
                }
            };
            return list;
        }

        public static List<String> ScriptInfo(int amount)
        {
            List<String> list = new List<String>();

            list.Add(string.Format("Notepad++ Random Values plug-in: v{0}", Main.GetVersion()));
            list.Add(string.Format("Generate records: {0}", amount));
            list.Add(string.Format("Date: {0}", DateTime.Now.ToString("dd-MMM-yyyy HH:mm")));

            return list;
        }

        private static void GenerateCSV(StringBuilder sb, List<RandomValue> list, int amount, char sep)
        {
            // column headers
            for (var r = 0; r < list.Count; r++)
            {
                // add column separator
                if (r > 0) sb.Append(sep);

                // next value
                var val = list[r].Description;

                // add quotes when value contains separator
                if (val.IndexOf(sep) >= 0) val = string.Format("\"{0}\"", val);

                sb.Append(val);
            }
            sb.Append("\r\n");

            // add values
            for (var i = 0; i < amount; i++)
            {
                for (var r = 0; r < list.Count; r++)
                {
                    // add column separator
                    if (r > 0)
                    {
                        sb.Append(sep);
                    };

                    // next value
                    var val = list[r].NextValue();

                    // add quotes when value contains separator
                    if (val.IndexOf(sep) >= 0) val = string.Format("\"{0}\"", val);

                    sb.Append(val);
                }
                sb.Append("\r\n");
            };
        }
        private static void GenerateSQL(StringBuilder sb, List<RandomValue> list, int amount)
        {
            int SQLansi = Main.settings.SQLtype;
            var TABLE_NAME = Main.settings.GenerateTablename;
            string recidname = "_record_number";
            string SQL_TYPE = (Main.settings.SQLtype <= 1 ? (Main.settings.SQLtype == 0 ? "MySQL / MariaDB" : "MS-SQL") : "PostgreSQL");

            // default comment
            sb.Append("-- -------------------------------------\r\n");
            List<String> comment = ScriptInfo(amount);
            foreach (var str in comment) sb.Append(string.Format("-- {0}\r\n", str));
            sb.Append(string.Format("-- SQL type: {0}\r\n", SQL_TYPE));
            sb.Append("-- -------------------------------------\r\n");
            sb.Append(string.Format("CREATE TABLE {0} (\r\n\t", TABLE_NAME));

            switch (Main.settings.SQLtype)
            {
                case 1:
                    sb.Append(string.Format("{0} int IDENTITY(1,1) PRIMARY KEY,\r\n\t", recidname)); // MS-SQL
                    break;
                case 2:
                    sb.Append(string.Format("{0} SERIAL PRIMARY KEY,\r\n\t", recidname)); // PostgreSQL
                    break;
                default: // 0=MySQL/MariaDB
                    sb.Append(string.Format("{0} int NOT NULL AUTO_INCREMENT,\r\n\t", recidname)); // MySQL / MariaDB
                    break;
            }
            var cols = "\t";
            var enumcols1 = "";
            var enumcols2 = "";

            for (var r = 0; r < list.Count; r++)
            {
                // determine sql column name -> MySQL/MariaDB = `colname`, MS-SQL = [colname], PostgreSQL = "colname"
                string sqlname = SQLSafeName(list[r].Description);

                // determine sql datatype
                var sqltype = "varchar";
                if (list[r].DataType == RandomDataType.Integer) sqltype = "integer";
                if (list[r].DataType == RandomDataType.DateTime) sqltype = (Main.settings.SQLtype < 2 ? "datetime" : "timestamp"); // MySQL/MS-SQL = datetime, PostgreSQL=timestamp
                if (list[r].DataType == RandomDataType.Guid) sqltype = "varchar(36)";
                if (list[r].DataType == RandomDataType.Decimal)
                {
                    sqltype = string.Format("numeric({0},{1})", list[r].Width, list[r].FloatDec);
                }
                // for SQL varchar format needs width
                if (list[r].DataType == RandomDataType.String)
                {
                    sqltype = string.Format("varchar({0})", list[r].Width);
                }
                // for SQL numeric format always use point decimals
                if (list[r].DataType == RandomDataType.Decimal)
                {
                    list[r].FloatFormat.NumberDecimalSeparator = ".";
                }
                // for SQL date format always needs to be ISO format
                if (list[r].DataType == RandomDataType.DateTime)
                {
                    string masknew = "";
                    if (list[r].Mask.IndexOf("yy") >= 0) masknew += "yyyy-MM-dd";
                    if (list[r].Mask.IndexOf("H") >= 0) masknew += " HH:mm";
                    if (list[r].Mask.IndexOf("s") >= 0) masknew += ":ss";
                    if (list[r].Mask.IndexOf("f") >= 0) masknew += ".fff";

                    list[r].Mask = masknew.Trim();
                }

                // build SQL for Enum columns
                if ( (list[r].DataType == RandomDataType.String) && (list[r].ListRange != null) )
                {
                    var enumvals = string.Join("\", \"", list[r].ListRange.Distinct()).Replace("'", "''");
                    switch (Main.settings.SQLtype)
                    {
                        case 1: // MS-SQL
                                //case 2: // PostgreSQL
                                // constrains name is based on column name, for example "[test]" -> "[CHK_test]"
                            var chkname = SQLSafeName("CHK_" + list[r].Description);
                            var mscolate = "";
                            // Constrains for string or integer values
                            if (list[r].DataType == RandomDataType.String)
                            {
                                enumvals = string.Format("'{0}'", enumvals.Replace("\"", "'")); // use quotes
                                if (Main.settings.SQLtype == 1) mscolate = " COLLATE Latin1_General_CS_AS"; // MS-SQL case-sensitive
                            }
                            else
                            {
                                enumvals = enumvals.Replace("\"", ""); // no quotes
                            };
                            enumcols1 += string.Format("ALTER TABLE {0} ADD CONSTRAINT {1} CHECK({2}{3} IN ({4}));\r\n", TABLE_NAME, chkname, sqlname, mscolate, enumvals);
                            break;
                        // NOTE: Could also use CONSTRAINT..CHECK for both MS-SQL and PostgreSQL,
                        // even though PostgreSQL supports custom enum TYPE but it is less flexible than just CONSTRAINT..CHECK
                        case 2: // PostgreSQL
                            var postenum = SQLSafeName("enum_" + list[r].Description);
                            enumcols1 += string.Format("CREATE TYPE {0} AS ENUM ('{1}');\r\n", postenum, enumvals.Replace("\"", "'"));
                            enumcols2 += string.Format("ALTER TABLE {0} ALTER COLUMN {1} TYPE {2} USING ({1}::text)::{2};\r\n", TABLE_NAME, sqlname, postenum);
                            // for PostgreSQL, insert statements on ENUM column must always use quotes, so ('0', '1', '2') instead of (0, 1, 2)
                            if (list[r].DataType == RandomDataType.Integer) list[r].DataType = RandomDataType.String;
                            break;
                        default: // 0=MySQL / MariaDB
                            enumvals = enumvals.Replace("\"", "'"); // ENUM on MySQL/MariaDB is always treated as string value
                            enumcols1 += string.Format("ALTER TABLE {0} MODIFY COLUMN {1} ENUM('{2}');\r\n", TABLE_NAME, sqlname, enumvals);
                            // for MySQL/MariaDB, insert statements on ENUM column must always use quotes, so ('0', '1', '2') instead of (0, 1, 2)
                            if (list[r].DataType == RandomDataType.Integer) list[r].DataType = RandomDataType.String;
                            break;
                    }
                }

                sb.Append(String.Format("{0} {1}", sqlname, sqltype));
                cols += sqlname;
                if (r < list.Count-1)
                {
                    sb.Append(",\r\n\t");
                    cols += ",\r\n\t";
                };
            };

            // primary key definition for MySQL / MariaDB
            if (Main.settings.SQLtype == 0) sb.Append(string.Format(",\r\n\tprimary key({0})", recidname));

            sb.Append("\r\n);\r\n");

            var maxrec = 0;
            var MaxSQLrows = Main.settings.GenerateBatch;

            for (var i = 0; i < amount; i++)
            {
                if (i % MaxSQLrows == 0)
                {
                    maxrec = i + MaxSQLrows;
                    maxrec = (maxrec > amount ? amount : maxrec);

                    sb.Append("\r\n-- -------------------------------------\r\n");
                    sb.Append(String.Format("-- insert records {0} - {1}\r\n", (i+1), maxrec));
                    sb.Append("-- -------------------------------------\r\n");
                    sb.Append(string.Format("INSERT INTO {0} (\r\n", TABLE_NAME));
                    sb.Append(cols);
                    sb.Append("\r\n) VALUES");
                }

                sb.Append("\r\n(");
                for (var r = 0; r < list.Count; r++)
                {
                    if (r > 0)
                    {
                        sb.Append(", ");
                    };

                    // format next value, quotes for varchar and datetime
                    var str = list[r].NextValue();
                    if (str == "")
                    {
                        str = "NULL";
                    }
                    else
                    {
                        // quoted strings
                        if (   (list[r].DataType == RandomDataType.String)
                            || (list[r].DataType == RandomDataType.DateTime)
                            || (list[r].DataType == RandomDataType.Guid) ) str = string.Format("'{0}'", str);
                    }
                    sb.Append(str);
                };
                sb.Append(")");
                if (i < maxrec-1)
                {
                    sb.Append(",");
                }
                else
                {
                    sb.Append(";\r\n\r\n");
                };
            };

            // add enumeration columns
            if (enumcols1 != "") sb.Append(string.Format("-- Enumeration columns (optional)\r\n/*\r\n{0}{1}*/\r\n", enumcols1, enumcols2));

            // add comment table
            comment.Insert(0, "Table generated using");
            var tabcomment = string.Join("\r\n", comment).Replace("'", "''");
            sb.Append("-- Table comment\r\n");
            switch (Main.settings.SQLtype)
            {
                case 1:
                    sb.Append(string.Format("EXEC sp_addextendedproperty 'Comment', N'{1}', N'SCHEMA', DBO, N'TABLE', {0};\r\n", TABLE_NAME, tabcomment)); // MS-SQL
                    //sb.Append(string.Format("EXEC sys.sp_addextendedproperty @name = N'comment', @value = N'{0}' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'{1}'\r\nGO\r\n", coment, tablemmaf)); // MS-SQL alt
                    break;
                case 2:
                    sb.Append(string.Format("COMMENT ON TABLE {0} IS '{1}';\r\n", TABLE_NAME, tabcomment)); // PostgreSQL
                    break;
                default: // 0=MySQL / MariaDB
                    sb.Append(string.Format("ALTER TABLE {0} COMMENT '{1}';\r\n", TABLE_NAME, tabcomment)); // MySQL / MariaDB
                    break;
            }
        }

        private static string SQLSafeName(string sqlname)
        {
            var res = sqlname;

            // use brackets or quotes only when absolutely necessary
            if (res.Contains(" ") || res.Contains("'"))
            {
                if (Main.settings.SQLtype == 1) // MS-SQL
                    res = string.Format("[{0}]", res);
                else
                    res = string.Format("{1}{0}{1}", res, (Main.settings.SQLtype == 0 ? "`" : "\""));
            }

            return res;
        }

        private static string GetValidXMLValue(String strval)
        {

            strval = strval.Replace("&", "&amp;");
            strval = strval.Replace(">", "&gt;");
            strval = strval.Replace("<", "&lt;");
            strval = strval.Replace("<", "&lt;");

            return strval;
        }

        private static void AddXmlValue(
            XmlDocument doc,
            XmlNode root,
            string xpath,
            string value)
        {
            string[] parts = xpath.Split('/');

            XmlNode current = root;

            // Skip root element if already supplied
            int start = parts[0] == root.Name ? 1 : 0;

            for (int i = start; i < parts.Length; i++)
            {
                string part = parts[i];

                // Attribute
                if (part.StartsWith("@"))
                {
                    XmlElement element = current as XmlElement;

                    part = XmlConvert.EncodeLocalName(part.Substring(1));

                    if (element != null)
                        element.SetAttribute(part, value);

                    return;
                }

                // Text node
                if (part == "text()")
                {
                    current.InnerText = value;
                    return;
                }

                // Parse element name and optional index
                string name = part;
                int index = 1;

                int bracket = part.IndexOf('[');

                if (bracket >= 0)
                {
                    name = part.Substring(0, bracket);

                    index = int.Parse(
                        part.Substring(bracket + 1,
                        part.Length - bracket - 2));
                }

                // Find existing elements with this name
                name = XmlConvert.EncodeLocalName(name);
                XmlNodeList nodes = current.SelectNodes(name);

                // Create missing elements
                while (nodes.Count < index)
                {
                    current.AppendChild(doc.CreateElement(name));
                    nodes = current.SelectNodes(name);
                }

                current = nodes[index - 1];
            }

            // Path ends with an element
            current.InnerText = value;
        }

        private static void GenerateXML(StringBuilder sb, List<RandomValue> list, int amount)
        {
            // change to valid tagnames, outside of the amount-loop because it only needs to be done once per column description
            for (var r = 0; r < list.Count; r++)
            {
                list[r].Description = list[r].Description.Replace(' ', '_');
            }

            // XML root node
            sb.Append("<RandomValues>\r\n");

            // default comment
            sb.Append("\t<!--\r\n");
            List<String> comment = ScriptInfo(amount);
            foreach (var str in comment) sb.Append(string.Format("\t{0}\r\n", str));
            sb.Append("\t-->\r\n");

            XmlWriterSettings settings = new XmlWriterSettings
            {
                Indent = true,
                IndentChars = "\t",
                NewLineChars = "\r\n\t",
                OmitXmlDeclaration = true,
                ConformanceLevel = ConformanceLevel.Fragment
            };

            using (StringWriter sw = new StringWriter(sb))
            {
                // random XML values
                for (var i = 0; i < amount; i++)
                {
                    //sb.Append(string.Format("\t<{0}>\r\n", Main.settings.GenerateTablename));

                    // next record, new XML document for this record only
                    XmlDocument xmldoc = new XmlDocument();
                    XmlElement xmlroot = xmldoc.CreateElement(Main.settings.GenerateTablename);
                    xmldoc.AppendChild(xmlroot);

                    for (var r = 0; r < list.Count; r++)
                    {
                        var val = GetValidXMLValue(list[r].NextValue());

                        // add value and incl. interpreting the XPath from column name
                        AddXmlValue(xmldoc, xmlroot, list[r].Description, val);
                    }

                    // Append this record's XML to the StringBuilder
                    sb.Append("\t");
                    using (XmlWriter writer = XmlWriter.Create(sw, settings))
                    {
                        xmlroot.WriteTo(writer);
                    }
                    sb.Append("\r\n");
                }
            }
            sb.Append("</RandomValues>\r\n");
        }

        private static void GenerateJSON(StringBuilder sb, List<RandomValue> list, int amount)
        {
            // for JSON numeric format always use point decimals
            for (var r = 0; r < list.Count; r++)
            {
                if (list[r].DataType == RandomDataType.Decimal)
                {
                    list[r].FloatFormat.NumberDecimalSeparator = ".";
                }
                // JSON names cannot contain double quote
                list[r].Description = list[r].Description.Replace("\"", "\\\""); // \"  Double quote
            }

            // generate JSON header
            sb.Append("{\r\n");

            // JSON doesn't support comments, add as values
            List<String> comment = ScriptInfo(amount);
            foreach (var str in comment)
            {
                sb.Append(string.Format("\t\"{0}\",\r\n", str.Replace(": ", "\": \"")));
            }

            sb.Append(string.Format("\t\"{0}\":[\r\n", Main.settings.GenerateTablename));

            for (var i = 0; i < amount; i++)
            {
                sb.Append("\t\t{");
                for (var r = 0; r < list.Count; r++)
                {
                    // format next value, not quotes for numbers
                    var str = list[r].NextValue().Replace("\"", "\\\""); // \"  Double quote
                    if ((str == "") || ((list[r].DataType != RandomDataType.Decimal) && (list[r].DataType != RandomDataType.Integer))) str = string.Format("\"{0}\"", str);

                    // apend and comma 
                    sb.Append(string.Format("\r\n\t\t\t\"{0}\": {1}", list[r].Description, str));
                    if (r < list.Count - 1)
                    {
                        sb.Append(",");
                    };
                }
                sb.Append("\r\n\t\t}");
                if (i < amount-1)
                {
                    sb.Append(",");
                };
                sb.Append("\r\n");
            };
            sb.Append("\t]\r\n");
            sb.Append("}\r\n");
        }
    }
}
