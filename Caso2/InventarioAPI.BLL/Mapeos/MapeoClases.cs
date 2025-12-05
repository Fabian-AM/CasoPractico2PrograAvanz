using AutoMapper;
using Inventario.BLL.Dtos;
using Inventario.DAL.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventario.BLL.Mapeos
{
    public class MapeoClases : Profile
    {
        public MapeoClases()
        {
            CreateMap<Producto, ProductoDto>();
            CreateMap<ProductoDto, Producto>();

        }
    }
}
