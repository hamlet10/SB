import { Navigate, Route, Routes } from 'react-router-dom';
import type { ReactElement } from 'react';
import { DisenoPrincipal } from './componentes/DisenoPrincipal';
import { usarAutenticacion } from './contextos/ContextoAutenticacion';
import { PaginaConsulta } from './paginas/PaginaConsulta';
import { PaginaCrearRegistro } from './paginas/PaginaCrearRegistro';
import { PaginaEntidadesGubernamentales } from './paginas/PaginaEntidadesGubernamentales';
import { PaginaInicio } from './paginas/PaginaInicio';
import { PaginaInicioSesion } from './paginas/PaginaInicioSesion';
import { PaginaReporteSemanal } from './paginas/PaginaReporteSemanal';
import { PaginaUsuarios } from './paginas/PaginaUsuarios';

const RUTA_INICIO_SESION = '/inicio-sesion';
const RUTA_INICIO = '/inicio';

/** Exige una sesion activa y, cuando corresponde, el rol Administrador. */
function RutaProtegida({
  children,
  soloAdministrador = false,
}: {
  children: ReactElement;
  soloAdministrador?: boolean;
}) {
  const { estaAutenticado, esAdministrador } = usarAutenticacion();

  if (!estaAutenticado) {
    return <Navigate to={RUTA_INICIO_SESION} replace />;
  }

  if (soloAdministrador && !esAdministrador) {
    return <Navigate to={RUTA_INICIO} replace />;
  }

  return children;
}

export function App() {
  return (
    <Routes>
      <Route path={RUTA_INICIO_SESION} element={<PaginaInicioSesion />} />

      <Route
        element={
          <RutaProtegida>
            <DisenoPrincipal />
          </RutaProtegida>
        }
      >
        <Route path={RUTA_INICIO} element={<PaginaInicio />} />
        <Route path="/consulta" element={<PaginaConsulta />} />
        <Route
          path="/crear-registro"
          element={
            <RutaProtegida soloAdministrador>
              <PaginaCrearRegistro />
            </RutaProtegida>
          }
        />
        <Route path="/reporte-semanal" element={<PaginaReporteSemanal />} />
        <Route path="/entidades-gubernamentales" element={<PaginaEntidadesGubernamentales />} />
        <Route
          path="/usuarios"
          element={
            <RutaProtegida soloAdministrador>
              <PaginaUsuarios />
            </RutaProtegida>
          }
        />
      </Route>

      <Route path="*" element={<Navigate to={RUTA_INICIO} replace />} />
    </Routes>
  );
}
