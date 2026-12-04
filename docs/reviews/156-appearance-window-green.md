# Aparência · integração da janela

O responsável aprovou os 11 casos descritos no [RED](155-appearance-window-red.md). A ação na barra principal abre o diálogo com as abas Básico e Avançado. A prévia aplica os recursos no seu próprio escopo. A janela principal recebe a paleta após uma gravação bem-sucedida e ao abrir o perfil correspondente.

Build Release, formatação e os 50 casos focados passaram no WSL. Os 11 testes aprovados da janela seguem idênticos ao arquivo da revisão. A suíte completa passou com 1.445 casos, sendo 224 unitários e 1.221 de integração. Após o ajuste final de altura e de carregamento do XAML, build, formatação e os 11 casos de janela passaram novamente. As capturas em Avalonia e Skia usaram perfis fictícios e incluem ambas as abas e a largura mínima da janela principal.

O responsável confirmou a validação de Aparência no uso. O commit, o push e o Verify remoto ficam pendentes.
