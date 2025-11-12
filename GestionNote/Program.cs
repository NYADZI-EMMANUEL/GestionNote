using GestionNote.Entities;
using GestionNote.Services;
using GestionNote.Services.Impl;
using GestionNote.View;
using Microsoft.Extensions.DependencyInjection;
using GestionNote.Repository;
using GestionNote.Repository.Impl;

var ioc = new ServiceCollection();
ioc.AddSingleton<INoteRepository, NoteRepository>();
ioc.AddSingleton<INoteService, NoteService>();
ioc.AddSingleton<IEtudiantRepository, EtudiantRepository>();
ioc.AddSingleton<IEtudiantService, EtudiantService>();
ioc.AddSingleton<ConsoleView, ConsoleView>();
var provider = ioc.BuildServiceProvider();
var view = provider.GetService<ConsoleView>();
view?.Afficher();