
using ckEditor2.Shared.Models;
using ckEditor2.Shared.Models.UserSettingsModel;
using ckEditor2.Shared.v2;

namespace ckEditor2.Shared.Logic
{
    public static class ProcessLanguages
    {
        public static List<Language> GetListOfLanguagesToShow(StateContainer StateContainer)
        {
            var res = new List<Language>();

            if (StateContainer.LanguagesModel.languages.Length == 0)
            {
                return res;
            }

            var en = StateContainer.LanguagesModel.languages.Where(z => z.id == 1).SingleOrDefault();
            var listOfLanguagesToShow = StateContainer.UserSettings.linkedLanguages.OrderBy(z => z.languageId).ToList();

            if (!listOfLanguagesToShow.Any(z => z.languageId == en.id))
            {
                listOfLanguagesToShow.Add(new LinkedLanguage() { languageId = en.id });
            }

            foreach (var item in listOfLanguagesToShow.OrderBy(z => z.languageId))
            {
                var t = StateContainer.LanguagesModel.languages.Where(z => z.id == item.languageId).SingleOrDefault();

                if (t != null)
                {
                    res.Add(t);
                }
            }

            return res;
        }
    }
}
