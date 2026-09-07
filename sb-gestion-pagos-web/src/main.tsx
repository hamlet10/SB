import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';
import { BrowserRouter } from 'react-router-dom';
import { App } from './App';
import { ProveedorAutenticacion } from './contextos/ContextoAutenticacion';
import './estilos/global.css';

const ELEMENTO_RAIZ = 'root';

const contenedor = document.getElementById(ELEMENTO_RAIZ);

if (!contenedor) {
  throw new Error('No se encontro el elemento raiz de la aplicacion.');
}

createRoot(contenedor).render(
  <StrictMode>
    <BrowserRouter>
      <ProveedorAutenticacion>
        <App />
      </ProveedorAutenticacion>
    </BrowserRouter>
  </StrictMode>,
);
