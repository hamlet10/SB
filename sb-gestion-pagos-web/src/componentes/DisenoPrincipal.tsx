import { NavLink, Outlet, useLocation } from 'react-router-dom';
import { usarAutenticacion } from '../contextos/ContextoAutenticacion';

const RUTA_LOGO = '/recursos/SUPERINTENDENCIA_DE_BANCOS.png';
const RUTA_ICONO_INICIO = '/recursos/home.svg';

interface ElementoNavegacion {
  ruta: string;
  texto: string;
  soloAdministrador: boolean;
  usaIcono: boolean;
}

const ELEMENTOS_NAVEGACION: ElementoNavegacion[] = [
  { ruta: '/inicio', texto: 'Inicio', soloAdministrador: false, usaIcono: true },
  { ruta: '/consulta', texto: 'Consulta', soloAdministrador: false, usaIcono: false },
  { ruta: '/crear-registro', texto: 'Crear registro', soloAdministrador: true, usaIcono: false },
  { ruta: '/reporte-semanal', texto: 'Reporte semanal', soloAdministrador: false, usaIcono: false },
  {
    ruta: '/entidades-gubernamentales',
    texto: 'Entidades gubernamentales',
    soloAdministrador: false,
    usaIcono: false,
  },
  { ruta: '/usuarios', texto: 'Usuarios', soloAdministrador: true, usaIcono: false },
];

const TITULOS_POR_RUTA: Record<string, string> = {
  '/inicio': 'Inicio',
  '/consulta': 'Consulta de empleados',
  '/crear-registro': 'Crear registro de empleado',
  '/reporte-semanal': 'Reporte semanal de pagos',
  '/entidades-gubernamentales': 'Entidades gubernamentales',
  '/usuarios': 'Gestion de usuarios',
};

const TITULO_POR_DEFECTO = 'Sistema de Gestion de Pagos';

/**
 * Estructura visual de la aplicacion segun la maqueta entregada: barra lateral azul
 * institucional con el logo, titulo de pagina sobre el azul y panel gris que contiene
 * las tarjetas blancas de contenido.
 */
export function DisenoPrincipal() {
  const { usuario, esAdministrador, cerrarSesion } = usarAutenticacion();
  const ubicacion = useLocation();

  const elementosVisibles = ELEMENTOS_NAVEGACION.filter(
    (elemento) => !elemento.soloAdministrador || esAdministrador,
  );

  const tituloPagina =
    Object.entries(TITULOS_POR_RUTA).find(([ruta]) => ubicacion.pathname.startsWith(ruta))?.[1] ??
    TITULO_POR_DEFECTO;

  return (
    <div className="diseno-principal">
      <aside className="barra-lateral">
        <div className="barra-lateral__logo">
          <img src={RUTA_LOGO} alt="Superintendencia de Bancos de la Republica Dominicana" />
        </div>

        <nav className="barra-lateral__navegacion" aria-label="Navegacion principal">
          {elementosVisibles.map((elemento) => (
            <NavLink
              key={elemento.ruta}
              to={elemento.ruta}
              className={({ isActive }) =>
                `barra-lateral__enlace${isActive ? ' barra-lateral__enlace--activo' : ''}`
              }
            >
              {elemento.usaIcono && (
                <img className="barra-lateral__icono" src={RUTA_ICONO_INICIO} alt="" aria-hidden="true" />
              )}
              {elemento.texto}
            </NavLink>
          ))}
        </nav>

        <div className="barra-lateral__pie">
          <span className="barra-lateral__usuario">{usuario?.nombreCompleto}</span>
          <span className="barra-lateral__rol">{usuario?.rol}</span>
          <button type="button" className="barra-lateral__cerrar-sesion" onClick={cerrarSesion}>
            Cerrar sesion
          </button>
        </div>
      </aside>

      <div className="area-contenido">
        <header className="encabezado-pagina">
          <h1>{tituloPagina}</h1>
        </header>
        <main className="panel-contenido">
          <Outlet />
        </main>
      </div>
    </div>
  );
}
