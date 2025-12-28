using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Enums
{
  public class CommonEnums
  {
    public enum FormatType
    {
      MMMDDYYYY,
      MMMMDDYYYY,
      MM_DD_YYYY,
      MMDD,
      DateForSql,
      DateTimeForSql,
      DDMMYYYY,
      DDMMYYYY_HHMM,
      DDMMMYYYY,
      HHMMSS,
      DDDMMMYYYY,
      DDDMMMYYYY_HHMM,
      DDDMMMYYYY_HHMMSS,
      DDDMMMYYYY_withoutseparator,
      DDDDMMMYYYY,
      DDDDMMMYYYY_withcomma,
      DDDDMMMYYYY_withoutseparator,
      YYYYMMDD,
      YYMMDD,
      YYYY_MM_DD,
      DDMMMYYYYDDD,
      HHMM,
      DDDMMMYY,
      DDDMM,
      DDDMMMYY_yearwithpostrophe,
      DDMMYYYY_withoutseperator,
      DD_MM_YYYY,
      DDMMMMYYYY,
      HHMMSS_withoutseperator,
      DDMMYYYYTIME,
      DOW_Abbr,
      DOW,
      DDMMMYYYY_hyphen,
      DDMMMYYYYTIME_hyphen,
      DDMMMYY,
      DDMMMYY_withoutseperator,
      DDMMMCommaHHMM,
      d,
      t,
      g,
      DDMMYYHHMM_withoutseperator,
      YYYY_MM_DD_hyphen,
      StaahDateFormat,
      HHh_MMm,
      ZuluTime,
      DfloFolderFormat,
      DDMMMYYYY_Comma
    }

    public enum DatabaseName
    {
      FIT,
      SALES97,
      MIS,
      PRESETS,
      MYAPP,
      DHRUVLOG
    }

  }
}
