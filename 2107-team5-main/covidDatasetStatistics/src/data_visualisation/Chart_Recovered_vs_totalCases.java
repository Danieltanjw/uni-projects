/*
 * Done by: Reynard Neo
 */
package data_visualisation;

import java.awt.Font;
import java.io.File;  // Import the File class
import java.io.FileNotFoundException;  // Import this class to handle errors
import java.util.Scanner; // Import the Scanner class to read text files
import java.io.IOException;

import org.jfree.chart.ChartFactory;
import org.jfree.chart.ChartUtilities;
import org.jfree.chart.JFreeChart;
import org.jfree.chart.axis.Axis;
import org.jfree.chart.axis.NumberAxis;
import org.jfree.chart.labels.ItemLabelAnchor;
import org.jfree.chart.labels.ItemLabelPosition;
import org.jfree.chart.labels.StandardCategoryItemLabelGenerator;
import org.jfree.chart.plot.CategoryPlot;
import org.jfree.chart.plot.PlotOrientation;
import org.jfree.chart.renderer.category.CategoryItemRenderer;
import org.jfree.chart.title.LegendTitle;
import org.jfree.ui.TextAnchor;

public class Chart_Recovered_vs_totalCases{
	private static org.jfree.data.category.DefaultCategoryDataset createPercentageDataset(
			float percentage[], int ranking[], String country[], int lineCounter) {
		org.jfree.data.category.DefaultCategoryDataset dataset = new org.jfree.data.category.DefaultCategoryDataset( );
			
		
			int no_Of_BarChart_per_country = 3;
	      for (int i = 0; i < lineCounter; i++) {
	    	  dataset.addValue(percentage[i], country[i], country[i] + ", #" + ranking[i] + " ranking"); // display percentage
	      }
	      return dataset;
	   }
	
	public static void main(String[] args) {
		// TODO Auto-generated method stub
		/*
		 * Title of chart
		 */
		String TAG = "Top 5 Countries to recover from COVID-19";
		String chartTitle = TAG;
		
		String countriesAsValues[] = new String[54];
		/*
		 * y Axis Label
		 */
		String yAxisLabel = "Country, #Ranking";
		/*
		 * x Axis Label
		 */
		String xAxisLabel = "Recovered / Total Cases (%)";
		/*
		 * Arrays for sorting Top 5
		 */
		float percentage[] = new float[54];
		/*
		 * condition for FOR LOOP
		 */
		int lineCounter = 0;
		/*
		 * index of TOP 5 COUNTRIES
		 */
		float top5Percentage[] = new float[5];
		
		int[] ranking = new int[54];
		
		int[] top5Index = new int[5];
		
		try {
			/*
			 * hard code path of txt file from OUTPUTPATH in driver.java
			 * ingredient for parsing the barchart
			 */
	      File myObj = new File("/home/phamvanvung/recovered_vs_totalCases/part-r-00000");
	      Scanner myReader = new Scanner(myObj);
	      while (myReader.hasNextLine()) {
	    	  /*
	    	   * Read line by line
	    	   */
	        String data = myReader.nextLine();
	        /*
	         * end of text file then break from while loop
	         */
	        if (data != null) {   
	        	/*
	        	 * Txt file is TAB DELIMITED
	        	 */
		        String[] delimitedArray = data.split("\t", 2);
		        /*
		         * First column of txt file
		         */
		        countriesAsValues[lineCounter] = delimitedArray[0];
		        /*
		         * Second column of txt file but because i store ratio_case_density in a string
		         * I split with "_" delimiter
		         */
		        String[] delimitedArrayOf_Percentage = delimitedArray[1].split("_");
		        percentage[lineCounter] = Float.parseFloat(delimitedArrayOf_Percentage[0]);
		        
				ranking[lineCounter] = (int) Float.parseFloat(delimitedArrayOf_Percentage[1]);
		        /*
		         * Increment the condition for FOR LOOP
		         */
		        lineCounter++;
	        }
	      }
	      myReader.close();
	    } catch (FileNotFoundException e) {
	      System.out.println("An error occurred.");
	      e.printStackTrace();
	    }
		

		/*
		 * Stupid way to get top 5 ratio and index of the top 5 countries
		 */
		for (int i=0; i<lineCounter; i++){
		    if(top5Percentage[0] < percentage[i]){
		    	top5Percentage[0] = percentage[i];
		    	top5Index[0] = i;
		    }
		}
		System.out.println("first largest is "+top5Percentage[0]);
		for (int j=0; j<lineCounter; j++){
		    if(percentage[j] < top5Percentage[0] && percentage[j] > top5Percentage[1]){
		    	top5Percentage[1] = percentage[j];
		    	top5Index[1] = j;
		    }
		}
		System.out.println("second largest is "+top5Percentage[1]);
		for (int k=0;k<lineCounter; k++){
		    if(percentage[k]<top5Percentage[1] && percentage[k]>top5Percentage[2]){
		    	top5Percentage[2] = percentage[k];
		    	top5Index[2] = k;
		    }
		}
		
		System.out.println("third largest is "+top5Percentage[2]);
		for (int l=0;l<lineCounter; l++){
		    if(percentage[l]<top5Percentage[2] && percentage[l]>top5Percentage[3]){
		    	top5Percentage[3] = percentage[l];
		    	top5Index[3] = l;
		    }
		}
		
		System.out.println("fourth largest is "+top5Percentage[3]);
		for (int m=0;m<lineCounter; m++){
		    if(percentage[m]<top5Percentage[3] && percentage[m]>top5Percentage[4]){
		    	top5Percentage[4] = percentage[m];
		    	top5Index[4] = m;
		    }
		}
		System.out.println("fifth largest is "+top5Percentage[4]);
	
		
		/*
		 * Derive the top 5 ranking
		 */
		
		int[] top5Ranking = {ranking[top5Index[0]],ranking[top5Index[1]],ranking[top5Index[2]],ranking[top5Index[3]],ranking[top5Index[4]]};
		String newTop5Countries[] = {countriesAsValues[top5Index[0]],countriesAsValues[top5Index[1]],countriesAsValues[top5Index[2]],countriesAsValues[top5Index[3]],countriesAsValues[top5Index[4]]};
		/*
		 * Populate bar chart with title, y axis and x axis, 
		 * dataset (consisting of percentage, ranking, and 5 meaning top 5)
		 */
		//double[], double[], int[], string[], string[]
		JFreeChart top5_barChart = ChartFactory.createBarChart(
		         chartTitle,
		         yAxisLabel, xAxisLabel,
		         createPercentageDataset(top5Percentage, ranking, newTop5Countries, 5),
		         PlotOrientation.VERTICAL,
		         true,true,false);
		
		CategoryPlot plot = top5_barChart.getCategoryPlot();
		Font font3 = new Font("Roboto", Font.PLAIN, 25); 
		plot.getDomainAxis().setLabelFont(font3);
		plot.getRangeAxis().setLabelFont(font3);
		plot.getRangeAxis().setTickLabelFont(font3);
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
        renderer.setItemLabelFont(font3);
        
        
        /*
         * If you want to narrow the yaxis to make the y values readable
         */
        
/*		CategoryPlot plot = (CategoryPlot) totalCase_popDensity_ratio_lineChart.getPlot();
		NumberAxis rangeAxis = (NumberAxis) plot.getRangeAxis();
		rangeAxis.setRange(top5Percentage[4]-100, top5Percentage[0]);*/
		
        /*
         * If you are a 1920x1080 reso, this will be around 70% of your screen
         */
        
		int width = 1920;    /* Width of the image */          
		int height = 1080;   /* Height of the image */   
		
		/*
		 * Meaningful name for your chart in PNG
		 * found in /home/git/2107-team5/covidDatasetStatistics
		 */
		
		File top5_barChart_FileObj = new File( "top5_recovery_countries_bar_chart.png" );  

		try {
			ChartUtilities.saveChartAsPNG( top5_barChart_FileObj, top5_barChart, width, height);
		} catch (IOException e) {
			// TODO Auto-generated catch block
			e.printStackTrace();
		}
		
	}
	
	

}