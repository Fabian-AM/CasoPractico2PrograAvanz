using AutoMapper;
using Ordenes.BLL.Dtos;
using Ordenes.DAL.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ordenes.BLL.Mapeos
{
    public class MapeoClases : Profile
    {
        public MapeoClases()
        {
            CreateMap<Orden, OrdenDto>();
            CreateMap<OrdenDto, Orden>();
        }
    }
}
