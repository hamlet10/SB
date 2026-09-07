import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { Cargando, Mensaje, Tarjeta, describirError, formatearMoneda } from '../componentes/Comunes';
import { servicioReportes, servicioTiposEmpleado } from '../api/servicios';
import { usarAutenticacion } from '../contextos/ContextoAutenticacion';
import type { DefinicionTipoEmpleado, ReporteSemanal } from '../tipos/modelos';

/**
 * Panel de entrada: resume la nomina de la semana en curso y explica las formulas
 * vigentes, tomadas de los metadatos que publica la API.
 */
export function PaginaInicio() {
  const { usuario, esAdministrador } = usarAutenticacion();

  const [reporte, establecerReporte] = useState<ReporteSemanal | null>(null);
  const [tipos, establecerTipos] = useState<DefinicionTipoEmpleado[]>([]);
  const [cargando, establecerCargando] = useState(true);
  const [error, establecerError] = useState<{ texto: string; detalles: string[] } | null>(null);

  useEffect(() => {
    let vigente = true;

    async function cargar() {
      try {
        const [reporteObtenido, tiposObtenidos] = await Promise.all([
          servicioReportes.generarSemanal({ estado: 'Activo' }),
          servicioTiposEmpleado.listar(),
        ]);

        if (!vigente) {
          return;
        }

        establecerReporte(reporteObtenido);
        establecerTipos(tiposObtenidos);
      } catch (errorCapturado) {
        if (vigente) {
          establecerError(describirError(errorCapturado));
        }
      } finally {
        if (vigente) {
          establecerCargando(false);
        }
      }
    }

    void cargar();
    return () => {
      vigente = false;
    };
  }, []);

  if (cargando) {
    return <Cargando />;
  }

  return (
    <>
      {error && <Mensaje tipo="error" texto={error.texto} detalles={error.detalles} />}

      <Tarjeta
        titulo={`Bienvenido, ${usuario?.nombreCompleto ?? ''}`}
        descripcion="Resumen de la nomina de la semana en curso, considerando unicamente empleados activos."
      >
        <div className="rejilla-indicadores">
          <article className="indicador">
            <div className="indicador__etiqueta">Empleados activos</div>
            <div className="indicador__valor">{reporte?.cantidadEmpleados ?? 0}</div>
            <div className="indicador__detalle">Incluidos en el calculo semanal</div>
          </article>

          <article className="indicador">
            <div className="indicador__etiqueta">Total a pagar</div>
            <div className="indicador__valor">{formatearMoneda(reporte?.totalGeneral ?? 0)}</div>
            <div className="indicador__detalle">Suma de todos los tipos de contrato</div>
          </article>

          <article className="indicador">
            <div className="indicador__etiqueta">Tipos de contrato</div>
            <div className="indicador__valor">{tipos.length}</div>
            <div className="indicador__detalle">Configurados en el sistema</div>
          </article>

          <article className="indicador">
            <div className="indicador__etiqueta">Su perfil</div>
            <div className="indicador__valor" style={{ fontSize: '20px' }}>
              {usuario?.rol}
            </div>
            <div className="indicador__detalle">
              {esAdministrador
                ? 'Puede consultar, crear, editar y eliminar registros'
                : 'Puede consultar registros y generar reportes'}
            </div>
          </article>
        </div>
      </Tarjeta>

      {reporte && reporte.resumenPorTipo.length > 0 && (
        <Tarjeta
          titulo="Distribucion por tipo de contrato"
          descripcion="Cantidad de empleados y monto acumulado de la semana."
          acciones={
            <Link className="boton boton--secundario" to="/reporte-semanal">
              Ver reporte completo
            </Link>
          }
        >
          <div className="contenedor-tabla">
            <table className="tabla">
              <thead>
                <tr>
                  <th>Tipo de contrato</th>
                  <th className="tabla__numero">Empleados</th>
                  <th className="tabla__numero">Total pagado</th>
                </tr>
              </thead>
              <tbody>
                {reporte.resumenPorTipo.map((resumen) => (
                  <tr key={resumen.claveTipo}>
                    <td>
                      <span className="etiqueta-tipo">{resumen.nombreTipo}</span>
                    </td>
                    <td className="tabla__numero">{resumen.cantidadEmpleados}</td>
                    <td className="tabla__numero">{formatearMoneda(resumen.totalPagado)}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </Tarjeta>
      )}

      <Tarjeta
        titulo="Formulas de calculo vigentes"
        descripcion="El sistema aplica automaticamente la formula que corresponde a cada tipo de contrato."
      >
        <ul className="lista-formulas">
          {tipos.map((tipo) => (
            <li key={tipo.claveTipo}>
              <div className="lista-formulas__tipo">{tipo.nombre}</div>
              <div className="lista-formulas__formula">{tipo.descripcionFormula}</div>
            </li>
          ))}
        </ul>
      </Tarjeta>
    </>
  );
}
