/*
 * Done by: Cheng Zhi Wen
 */
package data_visualisation;

import java.awt.Font;
import java.io.File;
import java.io.File;  // Import the File class
import java.io.FileNotFoundException;  // Import this class to handle errors
import java.util.Scanner; // Import the Scanner class to read text files
import java.io.IOException;

import org.jfree.chart.ChartFactory;
import org.jfree.chart.ChartUtilities;
import org.jfree.chart.JFreeChart;
import org.jfree.chart.axis.NumberAxis;
import org.jfree.chart.labels.ItemLabelAnchor;
import org.jfree.chart.labels.ItemLabelPosition;
import org.jfree.chart.labels.StandardCategoryItemLabelGenerator;
import org.jfree.chart.plot.CategoryPlot;
import org.jfree.chart.plot.PlotOrientation;
import org.jfree.chart.renderer.category.CategoryItemRenderer;
import org.jfree.ui.TextAnchor;

public class Chart_TotalCase_popDensity{
	private static org.jfree.data.category.DefaultCategoryDataset createRatioDataset(
			double totalCasePopDensityRatio[], double popDensity[], int totalCase[], String barChartArray[], String country[], int lineCounter) {
		org.jfree.data.category.DefaultCategoryDataset dataset = new org.jfree.data.category.DefaultCategoryDataset( );
			int no_Of_BarChart_per_country = 3;
	      for (int i = 0; i < lineCounter; i++) {
	    	  dataset.addValue(totalCasePopDensityRatio[i], barChartArray[0] , country[i]); // display ratio per hundred thousand people aka my analysis as the 1st bar chart
	    	  dataset.addValue(totalCase[i], barChartArray[1] , country[i]); // display total case per hundred thousand people as 2nd bar chart
	    	  dataset.addValue(popDensity[i], barChartArray[2] , country[i]); // display pop density as 3rd bar chart
	      }
	      return dataset;
	   }
	
	public static void main(String[] args) {
		// TODO Auto-generated method stub
		
		 // Title of chart
		 
		String TAG = "Total Cases of TOP 5 COUNTRIES in comparison to Population Density";
		String chartTitle = TAG;
		
		 // Number of bar chart per country
		 
		String barChartArray[] = {"Case:PopDensity Ratio", "Total Case", "Population Density"}; // Number of bar charts per country
		String countriesAsValues[] = new String[54];
		
		 // y Axis Label
		 
		String yAxisLabel = "Country";
		
		 // x Axis Label
		 
		String xAxisLabel = "Score";
		
		 // Arrays for sorting Top 5
		 
		double totalCasePopDensityRatio[] = new double[54];
		int totalCase[] = new int[54];
		double popDensity[] = new double[54];
		
		 // condition for FOR LOOP
		 
		int lineCounter = 0;
		
		 // index of TOP 5 COUNTRIES
		 
		int top5RatioIndex[] = new int[5];
		
		 // index of TOP 5 COUNTRIES
		 
		int lower5RatioIndex[] = new int[5];
		
		try {
			
			 // hard code path of txt file from OUTPUTPATH in driver.java
			 // ingredient for parsing the barchart
			 
	      File myObj = new File("/home/phamvanvung/totalCase_popDensity_ratio/part-r-00000");
	      Scanner myReader = new Scanner(myObj);
	      while (myReader.hasNextLine()) {
	    	  
	    	   // Read line by line
	    	   
	        String data = myReader.nextLine();
	        
	         // end of text file then break from while loop
	         
	        if (data != null) {   
	        	
	        	 // Txt file is TAB DELIMITED
	        	 
		        String[] delimitedArray = data.split("\t", 2);
		        
		         // First column of txt file
		         
		        countriesAsValues[lineCounter] = delimitedArray[0];
		        
		         // Second column of txt file but because i store ratio_case_density in a string
		         // I split with "_" delimiter
		         
		        String[] delimitedArrayOf_Ratio_CaseNo_PopDensity = delimitedArray[1].split("_");
		        totalCasePopDensityRatio[lineCounter] = Double.parseDouble(delimitedArrayOf_Ratio_CaseNo_PopDensity[0]);
		        totalCase[lineCounter] = Integer.parseInt(delimitedArrayOf_Ratio_CaseNo_PopDensity[1]);
		        popDensity[lineCounter] = Double.parseDouble(delimitedArrayOf_Ratio_CaseNo_PopDensity[2]);
		        System.out.println("Country name is " + totalCasePopDensityRatio[lineCounter]);
		        System.out.println("Ratio is " + totalCasePopDensityRatio[lineCounter]);
		        
		         // Increment the condition for FOR LOOP
		         
		        lineCounter++;
	        }
	      }
	      myReader.close();
	    } catch (FileNotFoundException e) {
	      System.out.println("An error occurred.");
	      e.printStackTrace();
	    }
		
		
		 // initialise top 5 ratio and lower 5 ratio
		 
		double topBracket5Ratio[] = {totalCasePopDensityRatio[0], totalCasePopDensityRatio[0], totalCasePopDensityRatio[0], totalCasePopDensityRatio[0], totalCasePopDensityRatio[0]};
		double lowerBracket5Ratio[] = {totalCasePopDensityRatio[0], totalCasePopDensityRatio[0], totalCasePopDensityRatio[0], totalCasePopDensityRatio[0], totalCasePopDensityRatio[0]};
		
		
		 // Stupid way to get lower 5 ratio and index of the lower 5 countries
		 
		for (int i=0; i<lineCounter; i++){
		    if(lowerBracket5Ratio[0] > totalCasePopDensityRatio[i]){
		    	lowerBracket5Ratio[0] = totalCasePopDensityRatio[i];
		    	lower5RatioIndex[0] = i;
		    }
		}
		System.out.println("first smallest is "+lowerBracket5Ratio[0]);
		for (int j=0; j<lineCounter; j++){
		    if(totalCasePopDensityRatio[j] > lowerBracket5Ratio[0] && totalCasePopDensityRatio[j] < lowerBracket5Ratio[1]){
		    	lowerBracket5Ratio[1] = totalCasePopDensityRatio[j];
		    	lower5RatioIndex[1] = j;
		    }
		}
		System.out.println("second smallest is "+lowerBracket5Ratio[1]);
		for (int k=0;k<lineCounter; k++){
		    if(totalCasePopDensityRatio[k] > lowerBracket5Ratio[1] && totalCasePopDensityRatio[k] < lowerBracket5Ratio[2]){
		    	lowerBracket5Ratio[2] = totalCasePopDensityRatio[k];
		    	lower5RatioIndex[2] = k;
		    }
		}
		
		System.out.println("third smallest is "+lowerBracket5Ratio[2]);
		for (int l=0;l<lineCounter; l++){
		    if(totalCasePopDensityRatio[l] > lowerBracket5Ratio[2] && totalCasePopDensityRatio[l] < lowerBracket5Ratio[3]){
		    	lowerBracket5Ratio[3] = totalCasePopDensityRatio[l];
		    	lower5RatioIndex[3] = l;
		    }
		}
		
		System.out.println("fourth smallest is "+lowerBracket5Ratio[3]);
		for (int m=0;m<lineCounter; m++){
		    if(totalCasePopDensityRatio[m] > lowerBracket5Ratio[3] && totalCasePopDensityRatio[m] < lowerBracket5Ratio[4]){
		    	lowerBracket5Ratio[4] = totalCasePopDensityRatio[m];
		    	lower5RatioIndex[4] = m;
		    }
		}
		System.out.println("fifth smallest is "+lowerBracket5Ratio[4]);
		
		
		 // Stupid way to get top 5 ratio and index of the top 5 countries
		 
		for (int i=0; i<lineCounter; i++){
		    if(topBracket5Ratio[0] < totalCasePopDensityRatio[i]){
		    	topBracket5Ratio[0] = totalCasePopDensityRatio[i];
		    	top5RatioIndex[0] = i;
		    }
		}
		System.out.println("first largest is "+topBracket5Ratio[0]);
		for (int j=0; j<lineCounter; j++){
		    if(totalCasePopDensityRatio[j] < topBracket5Ratio[0] && totalCasePopDensityRatio[j] > topBracket5Ratio[1]){
		    	topBracket5Ratio[1] = totalCasePopDensityRatio[j];
		    	top5RatioIndex[1] = j;
		    }
		}
		System.out.println("second largest is "+topBracket5Ratio[1]);
		for (int k=0;k<lineCounter; k++){
		    if(totalCasePopDensityRatio[k]<topBracket5Ratio[1] && totalCasePopDensityRatio[k]>topBracket5Ratio[2]){
		    	topBracket5Ratio[2] = totalCasePopDensityRatio[k];
		    	top5RatioIndex[2] = k;
		    }
		}
		
		System.out.println("third largest is "+topBracket5Ratio[2]);
		for (int l=0;l<lineCounter; l++){
		    if(totalCasePopDensityRatio[l]<topBracket5Ratio[2] && totalCasePopDensityRatio[l]>topBracket5Ratio[3]){
		    	topBracket5Ratio[3] = totalCasePopDensityRatio[l];
		    	top5RatioIndex[3] = l;
		    }
		}
		
		System.out.println("fourth largest is "+topBracket5Ratio[3]);
		for (int m=0;m<lineCounter; m++){
		    if(totalCasePopDensityRatio[m]<topBracket5Ratio[3] && totalCasePopDensityRatio[m]>topBracket5Ratio[4]){
		    	topBracket5Ratio[4] = totalCasePopDensityRatio[m];
		    	top5RatioIndex[4] = m;
		    }
		}
		System.out.println("fifth largest is "+topBracket5Ratio[4]);
		
		
		 // Derive the lower 5 country name, pop density, total cases
		 
		String countries_Of_Lower5Ratio[] = {countriesAsValues[lower5RatioIndex[0]],countriesAsValues[lower5RatioIndex[1]],countriesAsValues[lower5RatioIndex[2]],countriesAsValues[lower5RatioIndex[3]],countriesAsValues[lower5RatioIndex[4]]};
		double populationDensity_Of_Lower5Ratio[] = {popDensity[lower5RatioIndex[0]],popDensity[lower5RatioIndex[1]],popDensity[lower5RatioIndex[2]],popDensity[lower5RatioIndex[3]],popDensity[lower5RatioIndex[4]]};
		int totalCase_Of_Lower5Ratio[] = {totalCase[lower5RatioIndex[0]],totalCase[lower5RatioIndex[1]],totalCase[lower5RatioIndex[2]],totalCase[lower5RatioIndex[3]],totalCase[lower5RatioIndex[4]]};
	
		
		
		 // Derive the top 5 country name, pop density, total cases
		 
		String newTop5Countries[] = {countriesAsValues[top5RatioIndex[0]],countriesAsValues[top5RatioIndex[1]],countriesAsValues[top5RatioIndex[2]],countriesAsValues[top5RatioIndex[3]],countriesAsValues[top5RatioIndex[4]]};
		double populationDensity_Of_Top5Ratio[] = {popDensity[top5RatioIndex[0]],popDensity[top5RatioIndex[1]],popDensity[top5RatioIndex[2]],popDensity[top5RatioIndex[3]],popDensity[top5RatioIndex[4]]};
		int totalCase_Of_Top5Ratio[] = {totalCase[top5RatioIndex[0]],totalCase[top5RatioIndex[1]],totalCase[top5RatioIndex[2]],totalCase[top5RatioIndex[3]],totalCase[top5RatioIndex[4]]};
		
		
		 // Populate bar chart with title, y axis and x axis, 
		 // dataset (consisting of ratio, density, total case, barchartarray meaning 3 types of bar chart per country, 
		 // country names, and 5 meaning top 5)
		 
		//double[], double[], int[], string[], string[]
		JFreeChart top5_barChart = ChartFactory.createBarChart(
		         chartTitle,
		         yAxisLabel, xAxisLabel,
		         createRatioDataset(topBracket5Ratio, populationDensity_Of_Top5Ratio, totalCase_Of_Top5Ratio, barChartArray, newTop5Countries, 5),
		         PlotOrientation.VERTICAL,
		         true,true,false);
		
		
		 // Populate bar chart with title, y axis and x axis, 
		 // dataset (consisting of ratio, density, total case, barchartarray meaning 3 types of bar chart per country, 
		 // country names, and 5 meaning top 5)
		 
		//double[], double[], int[], string[], string[]
		JFreeChart lower5_barChart = ChartFactory.createBarChart(
		         chartTitle,
		         yAxisLabel, xAxisLabel,
		         createRatioDataset(lowerBracket5Ratio, populationDensity_Of_Lower5Ratio, totalCase_Of_Lower5Ratio, barChartArray, countries_Of_Lower5Ratio, 5),
		         PlotOrientation.VERTICAL,
		         true,true,false);
		
		CategoryPlot plot = top5_barChart.getCategoryPlot();
		Font font3 = new Font("Roboto", Font.PLAIN, 25); 
		plot.getDomainAxis().setLabelFont(font3);
		plot.getRangeAxis().setLabelFont(font3);
		plot.getRangeAxis().setTickLabelFont(font3);
		
		CategoryPlot plot2 = lower5_barChart.getCategoryPlot();
		plot2.getDomainAxis().setLabelFont(font3);
		plot2.getRangeAxis().setLabelFont(font3);
		plot2.getRangeAxis().setTickLabelFont(font3);

/*
 * To put the values on top the bar chart
 * COPY and PASTE WILL DO
*/

		CategoryItemRenderer renderer = ((CategoryPlot)top5_barChart.getPlot()).getRenderer();

        renderer.setBaseItemLabelGenerator(new StandardCategoryItemLabelGenerator());
        renderer.setBaseItemLabelsVisible(true);
        ItemLabelPosition position = new ItemLabelPosition(ItemLabelAnchor.OUTSIDE12, 
                TextAnchor.TOP_CENTER);
        renderer.setBasePositiveItemLabelPosition(position);
        
        
		 // To put the values on top the bar chart
		 // COPY and PASTE WILL DO
		 
		
		CategoryItemRenderer renderer2 = ((CategoryPlot)lower5_barChart.getPlot()).getRenderer();

        renderer2.setBaseItemLabelGenerator(new StandardCategoryItemLabelGenerator());
        renderer2.setBaseItemLabelsVisible(true);
        ItemLabelPosition position2 = new ItemLabelPosition(ItemLabelAnchor.OUTSIDE12, 
                TextAnchor.TOP_CENTER);
        renderer2.setBasePositiveItemLabelPosition(position2);
        
        
         // If you want to narrow the yaxis to make the y values readable
         
        
//		CategoryPlot plot = (CategoryPlot) totalCase_popDensity_ratio_lineChart.getPlot();
//		NumberAxis rangeAxis = (NumberAxis) plot.getRangeAxis();
//		rangeAxis.setRange(topBracket5Ratio[4]-100, topBracket5Ratio[0]);
		
        
         // If you are a 1920x1080 reso, this will be around 70% of your screen
         
        
		int width = 1920;     //Width of the image           
		int height = 1080;    //Height of the image    
		
		
		 // Meaningful name for your chart in PNG
		 // found in /home/git/2107-team5/covidDatasetStatistics
		 
		
		File top5_barChart_FileObj = new File( "top5_totalCase_popDensity_ratio_bar_chart.png" );  
		
		File lower5_barChart_FileObj = new File( "lower5_totalCase_popDensity_ratio_bar_chart.png" );
		try {
			ChartUtilities.saveChartAsPNG( top5_barChart_FileObj, top5_barChart, width, height);
			
			ChartUtilities.saveChartAsPNG( lower5_barChart_FileObj, lower5_barChart, width, height);
		} catch (IOException e) {
			// TODO Auto-generated catch block
			e.printStackTrace();
		}
		
	}
	
	

}