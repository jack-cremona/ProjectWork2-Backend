using PW2_Gruppo2.Data;

namespace PW2_Gruppo2.Dto
{
    public class Mapper
    {
        //CONTACT
        public ContactReadDto MapEntityToDto(Contact c) => new()
        {   
            Id = c.Id,
            Name = c.Name,
            Surname = c.Surname,
            Title = c.Title,
            WorkRole = c.WorkRole,
            Gender = c.Gender,
            Birthday = c.Birthday,
            Notes = c.Notes,
            DateAdded = c.DateAdded.ToDateTime(TimeOnly.MinValue),
            IdContactType = c.IdContactType,
            ContactTypeDescription = c.ContactType?.Description ?? string.Empty,
            IdCompany = c.IdCompany,
            CompanyName = c.Company?.Denomination,
            IdAddress = c.IdAddress,
            Categories = string.Join(", ", c.Groups?
                .Select(g => g.Category?.Description ?? string.Empty) ?? []),
            MailAddresses = c.MailAddresses?
            .OrderBy(m => m.Priority)
            .Select(m => MapEntityToDto(m))
            .ToList() ?? new(),
            PhoneNumbers = c.PhoneNumbers?
            .OrderBy(p => p.Priority)
            .Select(p => MapEntityToDto(p))
            .ToList() ?? new()

        };

        public Contact MapDtoToEntity(ContactCreateDto dto) => new()
        {
            Name = dto.Name,
            Surname = dto.Surname,
            Title = dto.Title,
            WorkRole = dto.WorkRole,
            Gender = dto.Gender[0],
            Birthday = dto.Birthday,
            Notes = dto.Notes,
            IdAddress = dto.IdAddress,
            IdCompany = dto.IdCompany,
            IdContactType = dto.IdContactType,
            DateAdded = DateOnly.FromDateTime(DateTime.UtcNow)
        };

        public ContactListDto MapEntityToListDto(Contact c) => new()
        {
            Id = c.Id,
            Name = c.Name,
            Surname = c.Surname,
            Title = c.Title,
            WorkRole = c.WorkRole,
            Gender = c.Gender,
            Birthday = c.Birthday,
            Notes = c.Notes,
            DateAdded = c.DateAdded
        };

        //CONTACT TYPE
        public ContactTypeReadDto MapEntityToDto(ContactType c) => new()
        {
            Id = c.Id,
            Description = c.Description
        };

        public ContactType MapDtoToEntity(ContactTypeCreateDto dto) => new()
        {
            Description = dto.Description
        };


        //MAIL ADDRESS
        public MailAddressReadDto MapEntityToDto(MailAddress m) => new()
        {
            Id = m.Id,
            Mail = m.Mail,
            IdType = m.IdType,
            TypeDescription = m.Type?.Description ?? string.Empty,
            Priority = m.Priority
        };

        public MailAddress MapDtoToEntity(MailAddressCreateDto dto) => new()
        {
            Mail = dto.Mail,
            Priority = dto.Priority,
            IdType= dto.IdType,
            IdContact = dto.IdContact
        };

        public MailAddressListDto MapEntityToListDto(MailAddress m) => new()
        {
            Id = m.Id,
            Mail = m.Mail,
            Priority = m.Priority,
            IdContact = m.IdContact,
            IdType = m.IdType
        };

        //MAIL ADDRESS TYPE
        public MailAddressTypeReadDto MapEntityToDto(MailAddressType m) => new()
        {
            Id = m.Id,
            Description = m.Description
        };

        public MailAddressType MapDtoToEntity(MailAddressTypeCreateDto dto) => new()
        {
            Description = dto.Description
        };

        //PHONE NUMBER
        public PhoneNumberReadDto MapEntityToDto(PhoneNumber p) => new()
        {
            Id = p.Id,
            Number = p.Number,
            Prefix = p.Prefix,
            Nationality = p.Nationality,
            Priority = p.Priority,
            IdType = p.IdType,
            IdContact = p.IdContact
        };

        public PhoneNumber MapDtoToEntity(PhoneNumberCreateDto dto) => new()
        {
            Number = dto.Number,
            Prefix = dto.Prefix,
            Nationality = dto.Nationality,
            Priority = dto.Priority,
            IdType = dto.IdType,
            IdContact = dto.IdContact
        };

        public PhoneNumberListDto MapEntityToListDto(PhoneNumber p) => new()
        {
            Id = p.Id,
            Number = p.Number,
            Prefix = p.Prefix,
            Nationality = p.Nationality,
            Priority = p.Priority,
            IdContact = p.IdContact,
            IdType = p.IdType
        };

        //PHONE NUMBER TYPE
        public PhoneNumberTypeReadDto MapEntityToDto(PhoneNumberType p) => new()
        {
            Id = p.Id,
            Description = p.Description
        };

        public PhoneNumberType MapDtoToEntity(PhoneNumberTypeCreateDto dto) => new()
        {
            Description = dto.Description
        };

        //COMPANY
        /*public CompanyReadDto MapEntityToDto(Company c) => new()
        {
            Id = c.Id,
            Denomination = c.Denomination,
            IdAddress = c.IdAddress,
            Website = c.Website,
            VatNumber = c.VatNumber,
            Size = c.Size,
            Notes = c.Notes
        };*/

        public CompanyReadDto MapEntityToDto(Company c) => new()
        {
            Id = c.Id,
            Denomination = c.Denomination,
            IdAddress = c.IdAddress,
            Website = c.Website,
            VatNumber = c.VatNumber,
            Size = c.Size,
            Notes = c.Notes,
            Contacts = c.Contacts?
        .Select(contact => MapEntityToDto(contact))
        .ToList() ?? new()
        };

        public Company MapDtoToEntity(CompanyCreateDto dto) => new()
        {
            Denomination = dto.Denomination,
            IdAddress = (int)dto.IdAddress,
            Website = dto.Website,
            VatNumber = dto.VatNumber,
            Size = dto.Size,
            Notes = dto.Notes
        };

        public CompanyListDto MapEntityToListDto(Company co) => new()
        {
            Id = co.Id,
            Denomination = co.Denomination,
            Website = co.Website,
            VatNumber = co.VatNumber,
            Size = co.Size,
            Notes = co.Notes,
            ContactCount = co.Contacts?.Count ?? 0
        };

        //GROUP
        public GroupReadDto MapEntityToDto(Group g) => new()
        {
            IdContact = g.IdContact,
            IdCategory = g.IdCategory,
            ContactName = g.Contact != null
            ? g.Contact.Name + " " + g.Contact.Surname
            : string.Empty,
            CategoryDescription = g.Category?.Description ?? string.Empty
        };

        public Group MapDtoToEntity(GroupCreateDto dto) => new()
        {
            IdContact = dto.IdContact,
            IdCategory = dto.IdCategory
        };

        //CATEGORY
        public CategoryReadDto MapEntityToDto(Category c) => new()
        {
            Id = c.Id,
            Description = c.Description
        };

        public Category MapDtoToEntity(CategoryCreateDto dto) => new()
        {
            Description = dto.Description
        };

        //ADDRESS
        public AddressReadDto MapEntityToDto(Address a) => new()
        {
            Id = a.Id,
            AddressName = a.AddressName,
            City = a.City,
            PostalCode = a.PostalCode,
            Country = a.Country
        };

        public Address MapDtoToEntity(AddressCreateDto dto) => new()
        {
            AddressName = dto.AddressName,
            City = dto.City,
            PostalCode = dto.PostalCode,
            Country = dto.Country
        };

        public void MapDtoToEntity(AddressCreateDto dto, Address a)
        {
            a.AddressName = dto.AddressName;
            a.City = dto.City;
            a.PostalCode = dto.PostalCode;
            a.Country = dto.Country;
        }

        public void MapDtoToEntity(AddressPatchDto dto, Address a)
        {
            if (dto.AddressName is not null)
                a.AddressName = dto.AddressName;

            if (dto.City is not null)
                a.City = dto.City;

            if (dto.PostalCode is not null)
                a.PostalCode = dto.PostalCode;

            if (dto.Country is not null)
                a.Country = dto.Country;
        }


    }
}
