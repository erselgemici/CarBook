using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CarBook.Application.Features.Mediator.Results.FeatureResults;

namespace CarBook.Application.Features.Mediator.Queries.FeatureQueries
{
    // MediatR'da sorgu sınıfı IRequest<DönüşTipi> uygular. Parametre gerekmediği için içi boş;
    // görevi, MediatR'ın doğru handler'ı bulabilmesi için bir "etiket" olmak.
    public class GetFeatureQuery : IRequest<List<GetFeatureQueryResult>>
    {
    }
}
