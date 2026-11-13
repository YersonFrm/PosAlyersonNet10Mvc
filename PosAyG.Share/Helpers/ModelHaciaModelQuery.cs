using AutoMapper;
using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Querys;
using PosAyG.Dominio.Querys.Admin;
using PosAyG.Dominio.Querys.Inventario;
using PosAyG.Dominio.Querys.Ventas;
using PosAyG.Share.Helpers;
using PosAyG.Share.Ventas.Movimientos;

namespace PosAyG.Share.Extensiones;

public class ModelHaciaModelQuery : Profile
{
    public ModelHaciaModelQuery()
    {
        CreateMap<Caja, CajasQuerys>()
            .ForMember(dest => dest.NombreUsuario, opt => opt.MapFrom(db => db.Usuario.NombreCompleto))
            .ForMember(dest => dest.NombreSucursal, opt => opt.MapFrom(db => db.Sucursal.Nombre));

        CreateMap<Clientes, ClientesQuerys>();

        CreateMap<Proveedores, ProveedoresQuerys>();

        CreateMap<Productos, ProductosQuerys>()
           .ForMember(dest => dest.NombreCategoria, opt => opt.MapFrom(db => db.Categoria.Nombre))
           .ForMember(dest => dest.NombreProveedor, opt => opt.MapFrom(db => db.Proveedor.RazonSocial));

        CreateMap<ProductoSucursales, ProductoSucursalesQuerys>()
            .ForMember(dest => dest.NombreProducto,
                opt => opt.MapFrom(db => db.Producto.Nombre))
            .ForMember(dest => dest.NombreCategoria,
                opt => opt.MapFrom(db => db.Producto.Categoria.Nombre))
            .ForMember(dest => dest.NombreProveedor,
                opt => opt.MapFrom(db => db.Producto.Proveedor.RazonSocial))
            .ForMember(dest => dest.CodigoBarras,
                opt => opt.MapFrom(db => db.Producto.CodigoBarras))
            .ForMember(dest => dest.NombreSucursal,
                opt => opt.MapFrom(db => db.Sucursal.Nombre))
            .ForMember(dest => dest.PrecioVenta,
                opt => opt.MapFrom(db => db.Producto.PrecioVenta))
            .ForMember(dest => dest.PrecioCompra,
                opt => opt.MapFrom(db => db.Producto.PrecioCompra))
            .ForMember(dest => dest.Itbis,
                opt => opt.MapFrom(db => db.Producto.Itbis))
            .ForMember(dest => dest.TieneDescuento,
                opt => opt.MapFrom(db => db.Descuentos.Any(d =>
                    d.Estado && d.FechaExpiracion > DateTime.Now)))
            .ForMember(dest => dest.PrecioConDescuento,
                opt => opt.MapFrom(db => db.Descuentos
                    .Where(d => d.Estado && d.FechaExpiracion > DateTime.Now)
                    .Select(d => (decimal?)d.PrecioConDescuento)
                    .FirstOrDefault()));

        CreateMap<Categorias, CategoriasQuerys>()
             .ForMember(dest => dest.NombrePadre, opt => opt.MapFrom(db => $"{db.Padre.Nombre}"));

        CreateMap<Categorias, SelectListItem>()
            .ForMember(dest => dest.Value, opt => opt.MapFrom(src => src.Id.ToString()))
            .ForMember(dest => dest.Text, opt => opt.MapFrom(src => src.Nombre))
            .ForMember(dest => dest.Disabled, opt => opt.MapFrom(src => !src.Estado));

        CreateMap<Roles, RolesQuerys>();

        CreateMap<Usuarios, UsuarioQuerys>()
            .ForMember(dest => dest.NombreRol,
                opt => opt.MapFrom(src => src.Roles.FirstOrDefault() != null ? src.Roles.FirstOrDefault().Name : "SIN ROL"));

        CreateMap<EntradasMercancias, EntradaMercanciaQuerys>()
            .ForMember(dest => dest.Proveedor, opt => opt.MapFrom(db => db.Proveedor.RazonSocial))
            .ForMember(dest => dest.Usuario, opt => opt.MapFrom(db => db.Usuario.NombreCompleto))
            .ForMember(dest => dest.NombreSucursal, opt => opt.MapFrom(db => db.Sucursal.Nombre));

        CreateMap<DetalleEntradaMercancia, DetalleEntradaMercanciaQuerys>()
            .ForMember(dest => dest.Producto, opt => opt.MapFrom(db => db.Producto.Nombre));

        CreateMap<Sucursales, SucursalesQuerys>();

        CreateMap<Venta, VentasQuerys>()
            .ForMember(dest => dest.CajaId,
                opt => opt.MapFrom(db => db.Caja.Id))

            .ForMember(dest => dest.NombreCaja,
                opt => opt.MapFrom(db => db.Caja.Nombre ?? "—"))

            .ForMember(dest => dest.NombreSucursal,
                opt => opt.MapFrom(db => db.Sucursal.Nombre ?? "SIN SUCURSAL"))
            .ForMember(dest => dest.NombreUsuario,
                opt => opt.MapFrom(db => db.Cajero.NombreCompleto))
            .ForMember(dest => dest.NombreCliente,
                opt => opt.MapFrom(db => db.Cliente != null ? db.Cliente.Nombre : null))
            .ForMember(dest => dest.Cantidad,
                opt => opt.MapFrom(db => db.DetalleVentas.Count()))
            .ForMember(dest => dest.RncCedulaCliente,
                opt => opt.MapFrom(db => db.Cliente != null ? db.Cliente.RncCedula : null))
            .ForMember(dest => dest.MetodoPago,
                opt => opt.MapFrom(db => db.MetodoPago.ToString()))
            .ForMember(dest => dest.Estado,
                opt => opt.MapFrom(db => db.Estado.ToString()))
            .ForMember(dest => dest.Cambio,
                opt => opt.MapFrom(db => db.MontoEfectivo > 0
                    ? Math.Max(0, db.MontoEfectivo - db.Total) : 0));

        CreateMap<DetallesVentas, DetallesVentasQuerys>()
            .ForMember(dest => dest.Nombre,
                opt => opt.MapFrom(db => db.Producto.Nombre))
            .ForMember(dest => dest.Cantidad,
                opt => opt.MapFrom(db => (decimal)db.Cantidad));

        CreateMap<Descuentos, DescuentosQuerys>()
            .ForMember(dest => dest.Producto,
                opt => opt.MapFrom(db => db.ProductoSucursal.Producto.Nombre))
            .ForMember(dest => dest.Sucursal,
                opt => opt.MapFrom(db => db.ProductoSucursal.Sucursal.Nombre))
            .ForMember(dest => dest.SucursalId,
                opt => opt.MapFrom(db => db.ProductoSucursal.Sucursal.Id))
            .ForMember(dest => dest.PrecioVenta,
                opt => opt.MapFrom(db => db.ProductoSucursal.Producto.PrecioVenta))
            .ForMember(dest => dest.Tipo,
                opt => opt.MapFrom(db => db.Tipo.ToString()))
            .ForMember(dest => dest.Expirado,
                opt => opt.MapFrom(db => db.FechaExpiracion < DateTime.Now));

        CreateMap<MovimientosCajas, MovimientosCajaQuerys>()
                .ForMember(dest => dest.NombreCaja,
                    opt => opt.MapFrom(db => db.Caja.Nombre))
                .ForMember(dest => dest.NombreUsuario,
                    opt => opt.MapFrom(db => db.Usuario.NombreCompleto))
                .ForMember(dest => dest.NombreSucursal,
                    opt => opt.MapFrom(db => db.Caja.Sucursal.Nombre))
                .ForMember(dest => dest.Tipo,
                    opt => opt.MapFrom(db => db.Tipo.ToString()));

        CreateMap<Sucursales, SucursalesQuerys>();


        CreateMap<Cotizaciones, CotizacionesQuerys>()
            .ForMember(dest => dest.VentaId, opt => opt.MapFrom(db => db.VentaId))
            .ForMember(dest => dest.NombreCliente, opt => opt.MapFrom(db => db.Cliente.Nombre))
            .ForMember(dest => dest.NombreVendedor, opt => opt.MapFrom(db => db.Vendedor.NombreCompleto))
            .ForMember(dest => dest.NombreSucursal, opt => opt.MapFrom(db => db.Sucursal.Nombre))
            .ForMember(dest => dest.Estado, opt => opt.MapFrom(db => db.Estado.ToString()))
            .ForMember(dest => dest.TieneVenta, opt => opt.MapFrom(db => db.VentaId.HasValue));


        CreateMap<Auditoria, AuditoriaQuerys>();
    }
}