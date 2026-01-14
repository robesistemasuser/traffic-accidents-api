using FluentValidation;

namespace TrafficAccidents.Application.Accidents.Queries.GetAccidents;

public sealed class GetAccidentsQueryValidator : AbstractValidator<GetAccidentsQuery>
{
  public GetAccidentsQueryValidator()
  {
    RuleFor(x => x.Department).MaximumLength(80);
    RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
    RuleFor(x => x.PageSize).InclusiveBetween(1, 100);

    RuleFor(x => x).Must(q =>
    {
      if (q.From.HasValue && q.To.HasValue)
        return q.From.Value <= q.To.Value;
      return true;
    }).WithMessage("'From' debe ser menor o igual a 'To'.");
  }
}
