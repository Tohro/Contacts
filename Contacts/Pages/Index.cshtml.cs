using Contacts.Domain.UseCases.CreateContact;
using Contacts.Domain.UseCases.DeleteContact;
using Contacts.Domain.UseCases.GetContacts;
using Contacts.Domain.UseCases.UpdateContact;
using Contacts.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Contacts.Pages
{
    public class IndexModel(
        GetAllContactsUseCase getAllContactsUseCase,
        CreateContactUseCase createContactUseCase,
        UpdateContactUseCase updateContactUseCase,
        DeleteContactUseCase deleteContactUseCase) : PageModel
    {
        public async Task OnGetAsync(CancellationToken cancellationToken)
        {
            Contacts = await getAllContactsUseCase.GetAllContactsAsync(cancellationToken);
        }

        public async Task<IActionResult> OnPostCreateContactAsync(
            [FromBody] ContactRequest request,
            CancellationToken cancellationToken)
        {
            await createContactUseCase.CreateContactAsync(
                request.Name, 
                request.MobilePhone, 
                request.JobTitle, 
                request.BirthDate, 
                cancellationToken);
            return new OkResult();
        }

        public async Task<IActionResult> OnPostUpdateContactAsync(
            [FromBody] ContactRequest request,
            CancellationToken cancellationToken)
        {
           var contact = await updateContactUseCase.UpdateContactAsync(
                request.Id!.Value,
                request.Name, 
                request.MobilePhone, 
                request.JobTitle, 
                request.BirthDate, 
                cancellationToken);
            //это не отлавливается, общий try в site.js
            if (contact == null) return new NoContentResult();
            return new OkResult();
        }

        public async Task<IActionResult> OnPostDeleteContactAsync(
            [FromBody] DeleteContactRequest request,
            CancellationToken cancellationToken)
        {
            var contact = await deleteContactUseCase.DeleteContactAsync(request.Id, cancellationToken);
            //это не отлавливается, общий try в site.js
            if (contact == null) return new NoContentResult();
            return new OkResult();
        }

        public record DeleteContactRequest(Guid Id);

        public record ContactRequest(
            Guid? Id,
            string Name, 
            string MobilePhone, 
            string JobTitle, 
            DateTime BirthDate);

        public IEnumerable<Contact> Contacts { get; set; } = [];
    }
}
