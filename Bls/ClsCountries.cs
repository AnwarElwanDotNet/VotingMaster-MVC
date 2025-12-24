namespace VoteMaster;

public class ClsCountries
{
    public List<CountryModel> GetAllCountries()
    {
        try
        {
            VotingContext votingContext = new VotingContext();
            var Countries = votingContext.TbCountries.ToList();
            return Countries;
        }
        catch
        {
            return new List<CountryModel>();
        }
    }

    public CountryModel editCountryById(int? id)
    {
        try
        {
            VotingContext votingContext = new VotingContext();
            var Country = votingContext.TbCountries.FirstOrDefault(a => a.Id == id);
            return Country;
        }
        catch
        {
            return new CountryModel();
        }
    }

    public bool saveCountry(CountryModel country)
    {
        try
        {
            VotingContext votingContext = new VotingContext();
            if (country.Id == 0)
            {
                votingContext.TbCountries.Add(country);
            }
            else
            {
                var editCountry = votingContext.TbCountries.FirstOrDefault(a => a.Id == country.Id);
                if (editCountry == null)
                {
                    return false;
                }
                editCountry.CountryName = country.CountryName;
            }
            votingContext.SaveChanges();
            return true;
        }
        catch
        {
            return false;
        }
    }


    public bool deleteCountry(int? id)
    {
        try
        {
            if (id != null)
            {
                VotingContext votingContext = new VotingContext();
                var deleteCountry = votingContext.TbCountries.FirstOrDefault(a => a.Id == id);
                votingContext.TbCountries.Remove(deleteCountry);
                votingContext.SaveChanges();
            }
            return true;
        }
        catch
        {
            return false;
        }
    }
}
