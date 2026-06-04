using Rentix.Catalogo.Business.DTOs.Booking;

namespace Rentix.Catalogo.API.Helpers;

public static class BookingHateoasHelper
{
    public static BookingLinksListDto BuildPagedCollectionLinks(
        string pathWithoutQuery,
        IQueryCollection query,
        int page,
        int limit,
        int totalPages)
    {
        string BuildHref(int targetPage)
        {
            var pairs = new List<KeyValuePair<string, string>>();
            foreach (var kv in query)
            {
                if (string.Equals(kv.Key, "page", StringComparison.OrdinalIgnoreCase))
                    continue;
                if (string.Equals(kv.Key, "limit", StringComparison.OrdinalIgnoreCase))
                    continue;
                pairs.Add(new KeyValuePair<string, string>(kv.Key, kv.Value.ToString()));
            }

            pairs.Add(new("page", targetPage.ToString()));
            pairs.Add(new("limit", limit.ToString()));
            var qs = string.Join("&", pairs.Select(p =>
                $"{Uri.EscapeDataString(p.Key)}={Uri.EscapeDataString(p.Value)}"));
            return string.IsNullOrEmpty(qs) ? pathWithoutQuery : $"{pathWithoutQuery}?{qs}";
        }

        BookingHrefDto? next = null;
        if (totalPages > 0 && page < totalPages)
            next = new BookingHrefDto { Href = BuildHref(page + 1) };

        BookingHrefDto? prev = null;
        if (page > 1 && totalPages > 0)
            prev = new BookingHrefDto { Href = BuildHref(page - 1) };

        return new BookingLinksListDto
        {
            Self = new BookingHrefDto { Href = BuildHref(page) },
            Next = next,
            Prev = prev
        };
    }
}
