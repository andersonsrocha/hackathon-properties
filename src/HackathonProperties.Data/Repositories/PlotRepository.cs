using HackathonProperties.Domain.Interfaces;
using HackathonProperties.Domain.Models;

namespace HackathonProperties.Data.Repositories;

public class PlotRepository(HackathonPropertiesContext context) : Repository<Plot>(context), IPlotRepository;