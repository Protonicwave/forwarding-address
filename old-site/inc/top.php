<?php /* Needs $title. With $dept set, shows that department's name and menu. */ ?>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.01 Transitional//EN" "http://www.w3.org/TR/html4/loose.dtd">
<html>
<head>
<meta http-equiv="Content-Type" content="text/html; charset=utf-8">
<title><?= $title ?></title>
<link rel="stylesheet" type="text/css" href="/style.css">
</head>
<body>
<table class="frame">
<tr><td colspan="3" class="top">University of Aldermouth<small><?= isset($dept) ? h($dept['Name']) : 'Est. 1961' ?></small></td></tr>
<tr><td colspan="3"><table class="tabs"><tr><td><a href="/">Home</a></td><td><a href="#">Prospective</a></td><td><a href="#">Current</a></td><td><a href="#">Alumni</a></td><td><a href="#">Depts A-Z</a></td><td><a href="#">Site Map</a></td><td><a href="#">Text only</a></td></tr></table></td></tr>
<tr><td class="side">
<?php if (isset($dept)) { ?>
<b><?= h($dept['Code']) ?> Menu</b><a href="#">&raquo; Welcome from HoD</a><a href="/dept.php?code=<?= h($dept['Code']) ?>">&raquo; UG Courses</a><a href="#">&raquo; PG Courses</a><a href="#">&raquo; Timetables (.doc)</a><a href="#">&raquo; Staff List</a><a href="#">&raquo; Intranet</a>
<?php } else { ?>
<b>Main Menu</b><a href="#">&raquo; Welcome from VC</a><a href="#">&raquo; Departments</a><a href="#">&raquo; Admissions</a><a href="#">&raquo; How to find us</a><a href="#">&raquo; Vacancies</a><a href="#">&raquo; Intranet</a>
<?php } ?>
<b>Search</b><form action="/search.php"><input size="12" name="q"> <input type="submit" value="Go"></form><p class="grey">Exact course titles only</p></td>
<td class="body">
